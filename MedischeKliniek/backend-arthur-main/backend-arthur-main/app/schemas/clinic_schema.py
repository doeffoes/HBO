from pydantic import BaseModel, Field, PositiveInt


class ClinicSchema(BaseModel):
    clinic_id: PositiveInt
    clinic_name: str = Field(max_length=100)
    address: str = Field(max_length=100)
    contact_information: str = Field(max_length=200)
    specialties_offered: str = Field(max_length=500)
