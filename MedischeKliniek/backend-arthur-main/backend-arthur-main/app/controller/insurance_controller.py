from app.business.insurance_service import InsuranceService
from app.exceptions.handlers.catches_insurance import catch_insurance_exceptions
from app.non_table_schemas.response_insurance_policy import ReponseInsurancePolicySchema


class InsuranceController:
    def __init__(self, insurance_service: InsuranceService) -> None:
        self.insurance_service: InsuranceService = insurance_service

    async def get_insurance_policy(self, user_bsn: int) -> ReponseInsurancePolicySchema | None:
        try:
            response_insurance: ReponseInsurancePolicySchema = await self.insurance_service.get_insurance_policy(user_bsn)
            return response_insurance

        except Exception as error:
            catch_insurance_exceptions(error)
