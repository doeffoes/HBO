from pydantic import BaseModel, ConfigDict, Field, PositiveInt


class PasswordsSchema(BaseModel):
    user_id: PositiveInt
    password: str = Field(..., max_length=128)
    current: int = 0

    model_config = ConfigDict(from_attributes=True)
