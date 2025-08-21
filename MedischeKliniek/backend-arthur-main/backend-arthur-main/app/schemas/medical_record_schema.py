from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class MedicalRecordSchema(BaseModel):
    record_id: PositiveInt
    patient_bsn: int = Field(ge=100000000, le=999999999)
    date_of_record: datetime
    diagnosis: str = Field(max_length=500)
    treatment: str = Field(max_length=500)
    medications_prescribed: str = Field(max_length=500)
    test_results: str = Field(max_length=500)
    follow_up_recommendations: str = Field(max_length=500)
