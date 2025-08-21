from typing import List

from app.controller.prescription_controller import PrescriptionController
from fastapi import APIRouter, Depends
from sqlalchemy.orm import Session

from app.business.prescription_service import PrescriptionService
from app.database import get_db
from app.middleware.process_cookie import session_cookie_to_bsn
from app.non_table_schemas.response_medication_schema import ResponseMedicationSchema
from app.repository.prescription_repository import PrescriptionRepository

prescription_router = APIRouter(
    prefix="/dashboard/prescription",
    tags=["prescription"],
)


@prescription_router.get("/", response_model=List[ResponseMedicationSchema] | None)
async def get_prescriptions(
    page: int,
    limit: int,
    user_bsn: str = Depends(session_cookie_to_bsn),
    search: str = "",
    db: Session = Depends(get_db),
) -> List[ResponseMedicationSchema] | None:

    prescription_repository: PrescriptionRepository = PrescriptionRepository(db)
    prescription_service: PrescriptionService = PrescriptionService(prescription_repository)
    prescription_controller: PrescriptionController = PrescriptionController(prescription_service)
    return await prescription_controller.get_prescriptions(page, limit, search, user_bsn)
