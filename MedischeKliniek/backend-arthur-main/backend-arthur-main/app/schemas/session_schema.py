from pydantic import BaseModel, ConfigDict, Field, field_validator
from datetime import datetime

from app.utils.session import create_session_date, create_session_id


class SessionSchema(BaseModel):
    session_id: str = Field(default_factory=create_session_id, max_length=64)
    BSN: int = Field(ge=100000000, le=999999999)
    session_end: datetime = Field(default_factory=create_session_date)

    @field_validator("session_id", mode="before")
    def generate_session_id(cls, session_id: str) -> str:
        if not session_id:
            return create_session_id()

        return session_id

    @field_validator("session_end", mode="before")
    def generate_session_end(cls, session_end: datetime) -> datetime:
        if not session_end:
            return create_session_date()

        return session_end

    model_config = ConfigDict(from_attributes=True)

    def is_session_expired(self) -> bool:
        return self.session_end < datetime.now()
