from sqlalchemy.orm import Session

from app.exceptions.not_found_error import NoInsuranceFound
from app.models.insurance_model import InsuranceModel
from app.schemas.insurance_schema import InsuranceSchema


class InsuranceRepository:
    def __init__(self, db: Session) -> None:
        self.db = db

    async def get_insurance(self, user_bsn: int) -> InsuranceSchema:
        insurance_row: InsuranceModel | None = self.db.query(InsuranceModel).filter(InsuranceModel.BSN == user_bsn).first()
        if not insurance_row:
            raise NoInsuranceFound()

        return InsuranceSchema.model_validate(insurance_row)
