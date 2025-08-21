from datetime import datetime

from pydantic import BaseModel, ConfigDict, Field, field_validator

from app.schemas.constants import province_list, user_type_list
from app.utils.validate_phone import validate_phone_number


class UserSchema(BaseModel):
    BSN: int = Field(..., ge=100000000, le=999999999)
    first_name: str = Field(..., max_length=255)
    middle_names: str = Field(None, max_length=255)
    last_name: str = Field(..., max_length=255)
    date_of_birth: datetime
    user_name: str = Field(..., max_length=16)
    user_type: str
    ice_contact_name: str = Field(None, max_length=255)
    ice_contact_phone: str = Field(None, max_length=20)
    profile_picture: str = Field(..., max_length=200)
    create_time: datetime
    last_login: datetime | None = None
    phone_number: str = Field(..., max_length=20)
    street_name: str = Field(..., max_length=255)
    address_number: str = Field(..., max_length=255)
    city: str = Field(..., max_length=255)
    postal_code: str = Field(..., max_length=7)
    province: str
    country_of_residence: str = Field(..., max_length=255)
    insurance_policy: str = Field(..., max_length=255)
    marital_status: str = Field(..., max_length=255)

    @field_validator("user_type")
    def validate_user_type(cls, user_type: str) -> str:
        if user_type not in user_type_list:
            raise ValueError(f"Invalid user type, must contain one of the following fields: {user_type_list}")
        return user_type

    @field_validator("province")
    def validate_province(cls, province: str) -> str:
        if province not in province_list:
            raise ValueError(f"Invalid province, must contain one of the following fields: {province_list}")
        return province

    @field_validator("ice_contact_phone")
    def validate_ice_contact_phone(cls, ice_contact_phone: str) -> str:
        return validate_phone_number(ice_contact_phone)

    @field_validator("phone_number")
    def validate_phone_number(cls, phone_number: str) -> str:
        return validate_phone_number(phone_number)

    model_config = ConfigDict(from_attributes=True)
