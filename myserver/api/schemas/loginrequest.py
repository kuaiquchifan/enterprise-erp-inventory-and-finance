from pydantic import BaseModel, Field

class LoginRequest(BaseModel):
    account: str = Field(min_length=1, max_length=255)
    password: str = Field(min_length=1, max_length=255)


class LoginUserResponse(BaseModel):
    id: int
    username: str
    name: str
    phone: str | None = None
    email: str | None = None
    organization_id: int | None = None
    department_id: int | None = None
    position: str | None = None
    avatar_url: str | None = None


class LoginResponse(BaseModel):
    access_token: str
    token_type: str = "bearer"
    expires_in: int
    user: LoginUserResponse