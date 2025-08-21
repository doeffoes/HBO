from pydantic import BaseModel, ConfigDict, Field
from datetime import datetime


class InsuranceSchema(BaseModel):
    BSN: int = Field(ge=100000000, le=999999999)
    policy_number: str = Field(max_length=255)
    provider_name: str = Field(max_length=255)
    coverage_description: str | None
    start_date: datetime
    end_date: datetime | None

    model_config = ConfigDict(from_attributes=True)
