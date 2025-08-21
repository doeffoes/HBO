from typing import List

from app.non_table_schemas.response_medication_schema import ResponseMedicationSchema
from app.utils.combine import combine_schemas
from sqlalchemy.orm import Session

from app.models.medication_model import MedicationModel
from app.models.prescription_model import PrescriptionModel
from app.schemas.medication_schema import MedicationSchema
from app.schemas.prescription_schema import PrescriptionSchema
from app.schemas.user_schema import UserSchema


class PrescriptionRepository:
    def __init__(self, db: Session) -> None:
        self.db: Session = db

    async def create_prescription(self, prescription_model: PrescriptionModel) -> None:
        self.db.add(prescription_model)
        self.db.commit()

    async def get_prescriptions_by_patient_bsn(self, patient_bsn: int, page: int, limit: int, name_part: str) -> List[ResponseMedicationSchema] | None:
        offset = (page - 1) * limit
        prescriptions_row_list: List[PrescriptionModel] | None = (
            self.db.query(PrescriptionModel)
            .join(MedicationModel)
            .filter(PrescriptionModel.patient_BSN == patient_bsn)
            .filter(MedicationModel.name.ilike(f"%{name_part}%"))
            .order_by(PrescriptionModel.prescription_id.asc())
            .offset(offset)
            .limit(limit)
            .all()
        )

        prescriptions_list: List[ResponseMedicationSchema] = []
        for presciption_row in prescriptions_row_list:
            presciption_schema: PrescriptionSchema = PrescriptionSchema.model_validate(presciption_row)
            medication_schema: MedicationSchema = MedicationSchema.model_validate(presciption_row.medication_info)
            user_schema: UserSchema = UserSchema.model_validate(presciption_row.medical_professional_info)

            prescriptions_list.append(
                combine_schemas(
                    [presciption_schema, medication_schema, user_schema],
                    ResponseMedicationSchema,
                    {
                        "first_name": "first_name_medical_professional",
                        "middle_names": "middle_names_medical_professional",
                        "last_name": "last_name_medical_professional",
                    },
                )
            )

        if not prescriptions_row_list:
            return None

        return prescriptions_list
