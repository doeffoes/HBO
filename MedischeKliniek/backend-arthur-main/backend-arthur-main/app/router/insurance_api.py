from fastapi import APIRouter, Depends
from sqlalchemy.orm import Session
from app.business.insurance_service import InsuranceService
from app.controller.insurance_controller import InsuranceController
from app.database import get_db
from app.middleware.process_cookie import session_cookie_to_bsn
from app.non_table_schemas.response_insurance_policy import ReponseInsurancePolicySchema
from app.repository.insurance_repository import InsuranceRepository
from app.repository.user_repository import UserRepository

insurance_router = APIRouter(
    prefix="/dashboard/insurance",
    tags=["insurance"],
)


@insurance_router.get("/")
async def get_insurance(
    user_bsn: str = Depends(session_cookie_to_bsn),
    db: Session = Depends(get_db),
) -> ReponseInsurancePolicySchema | None:
    insurance_repository: InsuranceRepository = InsuranceRepository(db)
    user_repository: UserRepository = UserRepository(db)

    insurance_service: InsuranceService = InsuranceService(insurance_repository, user_repository)
    insurance_controller: InsuranceController = InsuranceController(insurance_service)
    return await insurance_controller.get_insurance_policy(int(user_bsn))
