from fastapi import HTTPException

from app.exceptions.not_correct_error import JwtNotCorrectError


def catch_auth_exceptions(error: Exception) -> None:
    if isinstance(error, JwtNotCorrectError):
        raise HTTPException(status_code=401, detail="Invalid JWT")

    raise error
