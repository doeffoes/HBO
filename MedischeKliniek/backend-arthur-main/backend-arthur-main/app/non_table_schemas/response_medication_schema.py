from datetime import datetime

from pydantic import BaseModel, ConfigDict, Field, PositiveInt


class ResponseMedicationSchema(BaseModel):
    name: str = Field(..., max_length=255)
    type: str = Field(..., max_length=255)
    brand: str = Field(..., max_length=255)
    dosage: str = Field(..., max_length=255)
    amount: PositiveInt
    scientific_name: str = Field(..., max_length=255)

    frequency: str = Field(max_length=255)
    duration: str = Field(max_length=255)
    date_of_issue: datetime
    pharmacy_information: str = Field(max_length=65535)
    start_traject: datetime
    end_traject: datetime

    first_name_medical_professional: str = Field(..., max_length=255)
    middle_names_medical_professional: str = Field(None, max_length=255)
    last_name_medical_professional: str = Field(..., max_length=255)

    model_config = ConfigDict(from_attributes=True)
