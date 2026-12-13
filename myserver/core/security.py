from __future__ import annotations

import hashlib
import hmac
import re
from datetime import datetime, timedelta, timezone

import bcrypt
import jwt

from .config import settings


_LEGACY_SHA256_PATTERN = re.compile(r"^[0-9a-f]{64}$")


def hash_password(password: str) -> str:
    password_bytes = password.encode("utf-8")
    return bcrypt.hashpw(
        password_bytes,
        bcrypt.gensalt(rounds=12),
    ).decode("utf-8")


def verify_password(password: str, password_hash: str | None) -> bool:
    if not password_hash:
        return False

    password_bytes = password.encode("utf-8")

    if password_hash.startswith(("$2a$", "$2b$", "$2y$")):
        try:
            return bcrypt.checkpw(
                password_bytes,
                password_hash.encode("utf-8"),
            )
        except ValueError:
            return False

    # 兼容 init_db.py 原先生成的演示数据。
    if _LEGACY_SHA256_PATTERN.fullmatch(password_hash):
        candidate_hash = hashlib.sha256(
            f"demo:{password}".encode("utf-8")
        ).hexdigest()

        return hmac.compare_digest(
            candidate_hash.lower(),
            password_hash.lower(),
        )

    return False


def password_needs_rehash(password_hash: str | None) -> bool:
    return not (
        password_hash
        and password_hash.startswith(("$2a$", "$2b$", "$2y$"))
    )


def create_access_token(
    user_id: int,
    username: str,
    expires_minutes: int | None = None,
) -> str:
    lifetime = (
        expires_minutes
        if expires_minutes is not None
        else settings.ACCESS_TOKEN_EXPIRE_MINUTES
    )

    now = datetime.now(timezone.utc)
    payload = {
        "sub": str(user_id),
        "username": username,
        "iat": now,
        "exp": now + timedelta(minutes=lifetime),
    }

    return jwt.encode(
        payload,
        settings.SECRET_KEY,
        algorithm=settings.ALGORITHM,
    )


def decode_access_token(token: str) -> dict:
    return jwt.decode(
        token,
        settings.SECRET_KEY,
        algorithms=[settings.ALGORITHM],
    )