from datetime import datetime

from pydantic import BaseModel, ConfigDict, Field, PositiveInt


class PrescriptionSchema(BaseModel):
    prescription_id: int
    patient_BSN: int = Field(ge=100000000, le=999999999)
    medical_professional_BSN: int = Field(ge=100000000, le=999999999)
    medication: PositiveInt
    frequency: str = Field(max_length=255)
    duration: str = Field(max_length=255)
    date_of_issue: datetime
    pharmacy_information: str = Field(max_length=65535)
    start_traject: datetime
    end_traject: datetime

    model_config = ConfigDict(from_attributes=True)
