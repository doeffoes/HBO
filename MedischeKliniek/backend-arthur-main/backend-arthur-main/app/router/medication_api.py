
from fastapi import APIRouter, Depends
from sqlalchemy.orm import Session

from app.business.medication_service import MedicationService
from app.database import get_db
from app.middleware.process_cookie import session_cookie_to_bsn
from app.repository.medication_repository import MedicationRepository
from app.schemas.medication_schema import MedicationSchema

medication_router = APIRouter(
    prefix="/dashboard/medication",
    tags=["medication"],
)


@medication_router.post("/")
async def create_medication(medication_schema: MedicationSchema):
    print(medication_schema)
    return medication_schema


@medication_router.get("/{medication_id}", response_model=MedicationSchema)
async def get_medications(
    medication_id: int,
    user_bsn: str = Depends(session_cookie_to_bsn),
    db: Session = Depends(get_db),
) -> MedicationSchema:
    medication_repository: MedicationRepository = MedicationRepository(db)
    medication_service: MedicationService = MedicationService(medication_repository)
    medication: MedicationSchema = await medication_service.get_medication_by_id(medication_id)
    return medication
