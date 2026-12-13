from pydantic import BaseModel, Field
from myserver.api.schemas.loginrequest import LoginUserResponse

class RegisterRequest(BaseModel):
    name: str = Field(min_length=2, max_length=255)
    account: str = Field(min_length=1, max_length=255)
    password: str = Field(min_length=8, max_length=72)

class RegisterResponse(BaseModel):
    message: str
    user: LoginUserResponse