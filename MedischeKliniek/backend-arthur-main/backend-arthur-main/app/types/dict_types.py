import datetime
from typing import TypedDict

from app.schemas.medication_schema import MedicationSchema
from app.schemas.prescription_schema import PrescriptionSchema
from app.schemas.user_schema import UserSchema


class PrescriptionMedicationUserDict(TypedDict):
    prescription: PrescriptionSchema
    medication: MedicationSchema
    user: UserSchema


class KeyContrainsDict(TypedDict):
    delete_keys: list[str]


class JwtDict(TypedDict):
    exp: datetime.datetime
    sub: str
