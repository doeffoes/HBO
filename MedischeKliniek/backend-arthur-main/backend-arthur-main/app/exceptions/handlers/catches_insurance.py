from fastapi import HTTPException
from app.exceptions.not_found_error import NoInsuranceFound, NoUserFoundError


def catch_insurance_exceptions(error: Exception) -> None:
    if isinstance(error, NoUserFoundError):
        raise HTTPException(status_code=404, detail="BSN not associated with user")

    if isinstance(error, NoInsuranceFound):
        raise HTTPException(status_code=404, detail="No insurance found for the user")

    raise error
