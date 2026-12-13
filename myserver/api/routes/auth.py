from __future__ import annotations
import re
from jwt import InvalidTokenError

from datetime import datetime

from fastapi import APIRouter, Depends, HTTPException, Request, status, Header
from sqlalchemy import func, or_, select
from sqlalchemy.orm import Session
from sqlalchemy.exc import IntegrityError

from myserver.core.db import get_db
from myserver.core.config import settings
from myserver.core.security import (
    create_access_token,
    decode_access_token,
    hash_password,
    password_needs_rehash,
    verify_password,
)
from myserver.models.organization import Organization
from myserver.models.department import Department
from myserver.models.loginlog import LoginLog
from myserver.models.user import User
from myserver.api.schemas import (
    LoginRequest,
    LoginResponse,
    LoginUserResponse,
    LogoutResponse,
    RegisterRequest,
    RegisterResponse,
)


router = APIRouter(
    prefix="/api/auth",
    tags=["认证"],
)


def _client_ip(request: Request) -> str:
    if request.client is None:
        return ""
    return request.client.host


def _user_agent(request: Request) -> str:
    return request.headers.get("user-agent", "")[:255]


def _create_login_log(
    *,
    db: Session,
    user: User | None,
    account: str,
    request: Request,
    result: str,
    failure_reason: str | None = None,
) -> None:
    now = datetime.utcnow()

    db.add(
        LoginLog(
            user_id=user.id if user is not None else None,
            account=account,
            result=result,
            failure_reason=failure_reason,
            ip_address=_client_ip(request),
            user_agent=_user_agent(request),
            device_name=_user_agent(request)[:255],
            created_at=now,
            updated_at=now,
        )
    )

def _is_email(account: str) -> bool:
    return re.fullmatch(
        r"[^@\s]+@[^@\s]+\.[^@\s]+",
        account,
    ) is not None


def _is_phone(account: str) -> bool:
    return re.fullmatch(r"1[3-9]\d{9}", account) is not None


def _generate_username(account: str) -> str:
    if _is_email(account):
        username = account.split("@", maxsplit=1)[0]
    else:
        username = f"user_{account}"

    username = re.sub(r"[^a-zA-Z0-9_.-]", "_", username)
    return username[:230] or "user"


def _to_user_response(user: User) -> LoginUserResponse:
    return LoginUserResponse(
        id=user.id,
        username=user.username,
        name=user.name,
        phone=user.phone,
        email=user.email,
        organization_id=user.organization_id,
        department_id=user.department_id,
        position=user.position,
        avatar_url=user.avatar_url,
    )


def _get_bearer_token(authorization: str | None) -> str:
    if not authorization:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="缺少登录令牌。",
            headers={"WWW-Authenticate": "Bearer"},
        )

    scheme, separator, token = authorization.partition(" ")

    if (
        separator != " "
        or scheme.lower() != "bearer"
        or not token.strip()
    ):
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Authorization 格式无效。",
            headers={"WWW-Authenticate": "Bearer"},
        )

    return token.strip()




@router.post("/login",
    response_model=LoginResponse,
    responses={401: { "description": "账号或密码错误",},
        403: {"description": "账号已被禁用或锁定",},},
)
def login(
    data: LoginRequest,
    request: Request,
    db: Session = Depends(get_db),
) -> LoginResponse:
    account = data.account.strip()

    if not account:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail="请输入账号。",
        )

    statement = select(User).where(
        or_(
            User.username == account,
            User.phone == account,
            func.lower(User.email) == account.lower(),
        )
    )
    user = db.execute(statement).scalar_one_or_none()

    if user is None or not verify_password(data.password, user.password):
        _create_login_log(
            db=db,
            user=user,
            account=account,
            request=request,
            result="failed",
            failure_reason="invalid_account_or_password",
        )
        db.commit()

        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="账号或密码错误。",
            headers={"WWW-Authenticate": "Bearer"},
        )

    if user.status != "active":
        _create_login_log(
            db=db,
            user=user,
            account=account,
            request=request,
            result="failed",
            failure_reason=f"account_status:{user.status}",
        )
        db.commit()

        raise HTTPException(
            status_code=status.HTTP_403_FORBIDDEN,
            detail="账号已被禁用或锁定，请联系管理员。",
        )

    now = datetime.utcnow()

    if password_needs_rehash(user.password):
        user.password = hash_password(data.password)

    user.last_login_at = now

    access_token = create_access_token(
        user_id=user.id,
        username=user.username,
    )

    _create_login_log(
        db=db,
        user=user,
        account=account,
        request=request,
        result="success",
    )

    db.commit()
    db.refresh(user)

    return LoginResponse(
        access_token=access_token,
        token_type="bearer",
        expires_in=settings.ACCESS_TOKEN_EXPIRE_MINUTES * 60,
        user=LoginUserResponse(
            id=user.id,
            username=user.username,
            name=user.name,
            phone=user.phone,
            email=user.email,
            organization_id=user.organization_id,
            department_id=user.department_id,
            position=user.position,
            avatar_url=user.avatar_url,
        ),
    )

@router.post(
    "/logout",
    response_model=LogoutResponse,
)
def logout(
    authorization: str | None = Header(default=None),
    db: Session = Depends(get_db),
) -> LogoutResponse:
    token = _get_bearer_token(authorization)

    try:
        payload = decode_access_token(token)
    except InvalidTokenError as exc:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="登录令牌无效或已过期。",
            headers={"WWW-Authenticate": "Bearer"},
        ) from exc

    user_id = payload.get("sub")

    try:
        parsed_user_id = int(user_id)
    except (TypeError, ValueError) as exc:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="登录令牌内容无效。",
        ) from exc

    user = db.get(User, parsed_user_id)

    if user is None:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="用户不存在。",
        )

    return LogoutResponse(
        message="退出登录成功。",
    )


@router.post(
    "/register",
    response_model=RegisterResponse,
    status_code=status.HTTP_201_CREATED,
)
def register(
    data: RegisterRequest,
    db: Session = Depends(get_db),
) -> RegisterResponse:
    name = data.name.strip()
    account = data.account.strip()

    if not name:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail="请输入用户姓名。",
        )

    if not (_is_email(account) or _is_phone(account)):
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail="账号必须是有效的手机号或邮箱。",
        )

    if _is_email(account):
        account = account.lower()

    existing_user = db.execute(
        select(User).where(
            or_(
                User.phone == account,
                func.lower(User.email) == account.lower(),
            )
        )
    ).scalar_one_or_none()

    if existing_user is not None:
        raise HTTPException(
            status_code=status.HTTP_409_CONFLICT,
            detail="手机号或邮箱已经注册。",
        )

    base_username = _generate_username(account)
    username = base_username
    suffix = 1

    while db.execute(
        select(User.id).where(User.username == username)
    ).scalar_one_or_none() is not None:
        username = f"{base_username}_{suffix}"
        suffix += 1

    user = User(
        username=username,
        name=name,
        phone=account if _is_phone(account) else None,
        email=account if _is_email(account) else None,
        password=hash_password(data.password),
        position="普通用户",
        status="active",
        created_at=datetime.utcnow(),
    )

    db.add(user)

    try:
        db.commit()
    except IntegrityError as exc:
        db.rollback()
        raise HTTPException(
            status_code=status.HTTP_409_CONFLICT,
            detail="手机号、邮箱或用户名已经注册。",
        ) from exc

    db.refresh(user)

    return RegisterResponse(
        message="注册成功，请使用账号登录。",
        user=_to_user_response(user),
    )