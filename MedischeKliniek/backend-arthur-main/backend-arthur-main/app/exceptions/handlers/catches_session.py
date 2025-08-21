from fastapi import HTTPException

from app.exceptions.already_exist_error import SessionExistsError
from app.exceptions.not_found_error import NoSessionFoundError


def catch_session_exceptions(error: Exception) -> None:
    if isinstance(error, NoSessionFoundError):
        raise HTTPException(status_code=404, detail="session not found")

    if isinstance(error, SessionExistsError):
        raise HTTPException(status_code=404, detail="session already exists")
