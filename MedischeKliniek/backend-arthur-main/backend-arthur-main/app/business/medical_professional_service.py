from app.schemas.medical_professional_schema import MedicalProfessionalSchema

from ..models.medical_professional_model import MedicalProfessionalModel
from ..repository.medical_professional_repository import MedicalProfessionalRepository


class MedicalProfessionalService:
    def __init__(self, repository: MedicalProfessionalRepository):
        self.repository = repository

    async def create_medical_professional(
        self, medical_professional_model: MedicalProfessionalModel
    ):
        await self.repository.create_medical_professional(medical_professional_model)

    async def get_medical_professional_by_bsn(
        self, medical_professional_bsn: int
    ) -> MedicalProfessionalSchema:
        medical_professional: MedicalProfessionalSchema = (
            await self.repository.get_medical_professional_by_bsn(
                medical_professional_bsn
            )
        )
        return medical_professional
