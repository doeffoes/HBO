from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt, field_validator

from .constants import referral_status_list


class ReferralSchema(BaseModel):
    referral_id: PositiveInt
    patient_bsn: int = Field(ge=100000000, le=999999999)
    medical_professional_bsn: int = Field(ge=100000000, le=999999999)
    referred_to: str = Field(max_length=200)
    reason_for_referral: str = Field(max_length=200)
    date_of_referral: datetime
    referral_status: str

    @field_validator("referral_status")
    def validate_referral_status(cls, referral_status: str) -> str:
        if referral_status not in referral_status_list:
            raise ValueError(
                f"Invalid bloodtype, must contain one of the following fields: {referral_status_list}"
            )
        return referral_status
