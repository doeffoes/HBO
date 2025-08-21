from sqlalchemy.orm import Session

from app.exceptions.not_found_error import NoMedicalProfessionalFoundError
from app.schemas.medical_professional_schema import MedicalProfessionalSchema

from ..models.medical_professional_model import MedicalProfessionalModel


class MedicalProfessionalRepository:
    def __init__(self, db: Session) -> None:
        self.db = db

    async def create_medical_professional(self, medical_professional_model: MedicalProfessionalModel) -> None:
        self.db.add(medical_professional_model)
        self.db.commit()

    async def get_medical_professional_by_bsn(self, medical_professional_bsn: int) -> MedicalProfessionalSchema:
        medical_professional_row: MedicalProfessionalModel | None = self.db.query(MedicalProfessionalModel).filter(MedicalProfessionalModel.BSN == medical_professional_bsn).first()
        if not medical_professional_row:
            raise NoMedicalProfessionalFoundError()

        return MedicalProfessionalSchema.model_validate(medical_professional_row)
