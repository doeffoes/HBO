from datetime import datetime
from decimal import Decimal

from pydantic import (
    BaseModel,
    ConfigDict,
    EmailStr,
    Field,
    PositiveInt,
    field_validator,
)

from ..utils.validate_phone import validate_phone_number
from .constants import available_list


class MedicalProfessionalSchema(BaseModel):
    BSN: int = Field(ge=100000000, le=999999999)
    BIG_number: PositiveInt
    years_of_experience: PositiveInt
    degrees_and_certifications: str = Field(max_length=500)
    license_expiry_date: datetime
    languages_spoken: str = Field(max_length=500)
    work_schedule: str = Field(max_length=500)
    consultation_fee: PositiveInt
    availability_status: str
    contact_email: EmailStr
    office_phone: str
    review_rating: Decimal = Field(..., ge=0, le=5, max_digits=3, decimal_places=2)
    clinic_address: str
    specialties: str = Field(max_length=500)
    affiliated_clinics: int

    @field_validator("availability_status")
    def validate_availability_status(cls, validate_availability: str) -> str:
        if validate_availability not in available_list:
            raise ValueError(
                f"Invalid availability status, must contain the following fields: {available_list}"
            )
        return validate_availability

    @field_validator("office_phone")
    def validate_office_phone(cls, office_phone: str) -> str:
        return validate_phone_number(office_phone)

    model_config = ConfigDict(from_attributes=True)
