from pydantic import BaseModel, Field, PositiveInt


class MedicalProfessionalClinicSchema(BaseModel):
    medical_professional_bsn: int = Field(ge=100000000, le=999999999)
    clinic_id: PositiveInt
