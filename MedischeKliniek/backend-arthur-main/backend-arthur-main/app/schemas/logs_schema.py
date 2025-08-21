from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class LogsSchema(BaseModel):
    log_id: PositiveInt
    user_id: PositiveInt
    log_content: str = Field(max_length=500)
    timestamp: datetime
