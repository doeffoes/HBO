from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class DentalRecordSchema(BaseModel):
    record_id: PositiveInt
    patient_bsn: int = Field(ge=100000000, le=999999999)
    medical_professional_BSN: int = Field(ge=100000000, le=999999999)
    date_of_record: datetime
    dental_diagnosis: str = Field(max_length=500)
    treatment_provided: str = Field(max_length=500)
    teeth_cleaned: bool
    x_ray_results: str = Field(max_length=500)
    next_dental_appointment: datetime
