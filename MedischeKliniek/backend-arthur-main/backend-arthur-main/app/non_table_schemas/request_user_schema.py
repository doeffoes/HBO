from pydantic import Field, field_validator
from app.utils.auth import hash_password_with_salt
from app.schemas.user_schema import UserSchema


class RequestUserSchema(UserSchema):
    password: str = Field(..., max_length=128)

    @field_validator("password")
    def hash_password(cls, password: str) -> str:
        return hash_password_with_salt(password)
