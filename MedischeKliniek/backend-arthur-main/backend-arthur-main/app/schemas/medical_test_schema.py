from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class MedicalTestSchema(BaseModel):
    test_id: PositiveInt
    patient_BSN: int = Field(ge=100000000, le=999999999)
    medical_professional_bsn: int = Field(ge=100000000, le=999999999)
    test_name: str = Field(max_length=200)
    date_of_test: datetime
    results: str = Field(max_length=500)
    date_of_results: datetime
    lab_information: str = Field(max_length=500)
