from app.exceptions.not_found_error import NoUserFoundError
from app.non_table_schemas.response_insurance_policy import ReponseInsurancePolicySchema
from app.repository.insurance_repository import InsuranceRepository
from app.repository.user_repository import UserRepository
from app.schemas.insurance_schema import InsuranceSchema
from app.schemas.user_schema import UserSchema
from app.utils.combine import combine_schemas


class InsuranceService:
    def __init__(self, insurance_repository: InsuranceRepository, user_repository: UserRepository):
        self.insurance_repository: InsuranceRepository = insurance_repository
        self.user_repository: UserRepository = user_repository

    async def get_insurance(self, user_bsn: int) -> InsuranceSchema:
        return await self.insurance_repository.get_insurance(user_bsn)

    async def get_insurance_policy(self, user_bsn: int) -> ReponseInsurancePolicySchema:
        insurance: InsuranceSchema = await self.get_insurance(user_bsn)
        user: UserSchema | None = await self.user_repository.get_user_by_bsn(user_bsn)

        if user is None:
            raise NoUserFoundError()

        return combine_schemas([insurance, user], ReponseInsurancePolicySchema)
