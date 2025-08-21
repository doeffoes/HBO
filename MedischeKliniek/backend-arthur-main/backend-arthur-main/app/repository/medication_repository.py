from sqlalchemy.orm import Session

from app.exceptions.not_found_error import NoMedicationFoundError
from app.models.medication_model import MedicationModel
from app.schemas.medication_schema import MedicationSchema


class MedicationRepository:
    def __init__(self, db: Session) -> None:
        self.db = db

    async def create_medication(self, medication_model: MedicationModel) -> None:
        self.db.add(medication_model)
        self.db.commit()

    async def get_medication_by_id(self, medication_id: int) -> MedicationSchema:
        medication_row: MedicationModel | None = self.db.query(MedicationModel).filter(MedicationModel.medication_id == medication_id).first()
        if not medication_row:
            raise NoMedicationFoundError()

        return MedicationSchema.model_validate(medication_row)
