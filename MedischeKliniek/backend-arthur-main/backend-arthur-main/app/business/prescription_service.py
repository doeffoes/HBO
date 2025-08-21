from typing import List

from app.models.prescription_model import PrescriptionModel
from app.non_table_schemas.response_medication_schema import ResponseMedicationSchema
from app.repository.prescription_repository import PrescriptionRepository


class PrescriptionService:
    def __init__(
        self,
        prescription_repository: PrescriptionRepository,
    ) -> None:
        self.prescription_repository: PrescriptionRepository = prescription_repository

    async def create_prescription(self, prescription_model: PrescriptionModel) -> None:
        await self.prescription_repository.create_prescription(prescription_model)

    async def get_prescriptions(self, page: int, limit: int, name_part: str, user_bsn: str) -> List[ResponseMedicationSchema] | None:
        return await self.prescription_repository.get_prescriptions_by_patient_bsn(int(user_bsn), page, limit, name_part)
