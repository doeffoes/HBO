from pydantic import BaseModel, ConfigDict, Field, PositiveInt

from app.schemas.insurance_schema import InsuranceSchema


class ReponseInsurancePolicySchema(InsuranceSchema):
    first_name: str = Field(..., max_length=255)
    middle_names: str | None = Field(None, max_length=255)
    last_name: str = Field(..., max_length=255)
