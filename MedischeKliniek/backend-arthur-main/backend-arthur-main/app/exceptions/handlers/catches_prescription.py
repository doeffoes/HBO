from fastapi import HTTPException
from app.exceptions.not_found_error import NoBsnFoundError, NoMedicationFoundError, NoPrescriptionsFoundError, NoUserFoundError


def catch_prescription_exceptions(error: Exception) -> None:
    if isinstance(error, NoPrescriptionsFoundError):
        raise HTTPException(status_code=404, detail="No prescriptions found")

    if isinstance(error, NoBsnFoundError):
        raise HTTPException(status_code=404, detail="Invalid SID")

    if isinstance(error, NoMedicationFoundError):
        raise HTTPException(status_code=404, detail="Medication not found")

    if isinstance(error, NoUserFoundError):
        raise HTTPException(status_code=404, detail="User not found")

    raise error
