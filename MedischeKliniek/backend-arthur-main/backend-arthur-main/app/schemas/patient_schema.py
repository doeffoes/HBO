from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt, field_validator

from .constants import blood_types_list


class PatientSchema(BaseModel):
    patient_bsn: int = Field(ge=100000000, le=999999999)
    allergies: str = Field(max_length=500)
    medical_history: str = Field(
        max_length=1000
    )  # (Chronic conditions, surgeries, etc.)
    blood_type: str
    height: PositiveInt
    weight: PositiveInt
    current_medications: str = Field(max_length=500)
    smoking_status: str = Field(max_length=100)
    alcohol_consumption: str = Field(max_length=200)
    drugs_consumption: str = Field(max_length=200)
    exercise_routine: str = Field(max_length=200)
    primary_physician: str = Field(ge=100000000, le=999999999)
    date_of_registration: datetime
    family_history: str = Field(max_length=1000)

    @field_validator("blood_type")
    def validate_blood_type(cls, blood_type: str) -> str:
        if blood_type not in blood_types_list:
            raise ValueError(
                f"Invalid bloodtype, must contain one of the following fields: {blood_types_list}"
            )
        return blood_type
