from app.schemas.medication_schema import MedicationSchema

from ..models.medication_model import MedicationModel
from ..repository.medication_repository import MedicationRepository


class MedicationService:
    def __init__(self, repository: MedicationRepository):
        self.repository = repository

    async def create_medication(self, medication_model: MedicationModel) -> None:
        await self.repository.create_medication(medication_model)

    async def get_medication_by_id(self, medication_id: int) -> MedicationSchema:
        medication: MedicationSchema = await self.repository.get_medication_by_id(medication_id)
        return medication
