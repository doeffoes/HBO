from app.business.prescription_service import PrescriptionService
from app.exceptions.not_found_error import NoPrescriptionsFoundError
from app.exceptions.handlers.catches_prescription import catch_prescription_exceptions
from app.non_table_schemas.response_medication_schema import ResponseMedicationSchema


class PrescriptionController:
    def __init__(self, prescription_service: PrescriptionService) -> None:
        self.prescription_service: PrescriptionService = prescription_service

    async def get_prescriptions(self, page: int, limit: int, search: str, user_bsn: str) -> list[ResponseMedicationSchema] | None:
        try:
            enriched_prescriptions_list: list[ResponseMedicationSchema] | None = await self.prescription_service.get_prescriptions(page, limit, search, user_bsn)

            if not enriched_prescriptions_list:
                raise NoPrescriptionsFoundError()

            return enriched_prescriptions_list

        except Exception as error:
            catch_prescription_exceptions(error)
