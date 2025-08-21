
from fastapi import APIRouter, Depends
from sqlalchemy.orm import Session

from app.business.medical_professional_service import MedicalProfessionalService
from app.database import get_db
from app.middleware.process_cookie import session_cookie_to_bsn
from app.repository.medical_professional_repository import MedicalProfessionalRepository
from app.schemas.medical_professional_schema import MedicalProfessionalSchema

medical_professional_router = APIRouter(
    prefix="/dashboard/medicalprofessional",
    tags=["medicalprofessional"],
)


@medical_professional_router.post("/")
async def create_medical_professional(
    medical_professional_schema: MedicalProfessionalSchema,
):
    print(medical_professional_schema)
    return medical_professional_schema


@medical_professional_router.get("/{medical_professional_bsn}", response_model=MedicalProfessionalSchema)
async def get_medical_professional(
    medical_professional_bsn: int,
    user_bsn: str = Depends(session_cookie_to_bsn),
    db: Session = Depends(get_db),
) -> MedicalProfessionalSchema:
    medical_professional_repository: MedicalProfessionalRepository = MedicalProfessionalRepository(db)
    medical_professional_service = MedicalProfessionalService(medical_professional_repository)
    medical_professional: MedicalProfessionalSchema = await medical_professional_service.get_medical_professional_by_bsn(medical_professional_bsn)

    return medical_professional
