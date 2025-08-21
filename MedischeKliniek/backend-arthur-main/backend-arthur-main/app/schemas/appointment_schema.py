from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt, field_validator

from .constants import appointment_status


class AppointmentSchema(BaseModel):
    appointment_id: PositiveInt
    patient_bsn: int = Field(ge=100000000, le=999999999)
    medical_professional_bsn: int = Field(ge=100000000, le=999999999)
    appointment_date_and_time: datetime
    clinic_location: str = Field(max_length=255)
    reason_for_visit: str = Field(max_length=500)
    notes_or_observations: str = Field(max_length=500)
    status: str

    @field_validator("status")
    def validate_status(cls, value: str) -> str:
        if value not in appointment_status:
            raise ValueError(f"status must be one of the following: {appointment_status}")
        return value
