from pydantic_settings import BaseSettings
from pydantic_settings import SettingsConfigDict
from pathlib import Path
class Settings(BaseSettings):
    DATABASE_URL: str
    SECRET_KEY: str
    ALGORITHM: str
    ACCESS_TOKEN_EXPIRE_MINUTES: int

    model_config = SettingsConfigDict(
        env_file=Path(__file__).resolve().parents[1] / ".env",
        env_file_encoding="utf-8",
    )

settings = Settings()

def get_jwt_settings():
    return {
        "authjwt_secret_key": settings.SECRET_KEY,
        "authjwt_access_token_expires": settings.ACCESS_TOKEN_EXPIRE_MINUTES * 60  # 转换为秒
    }