from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class DentalProcedureSchema(BaseModel):
    procedure_id: PositiveInt
    patient_BSN: int = Field(ge=100000000, le=999999999)
    medical_professional_BSN: int = Field(ge=100000000, le=999999999)
    procedure_name: str = Field(max_length=100)
    date_of_procedure: datetime
    cost: PositiveInt
    materials_used: str = Field(max_length=200)
    anesthesia_used: str = Field(max_length=200)
