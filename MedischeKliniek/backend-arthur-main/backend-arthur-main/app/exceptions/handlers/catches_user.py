from fastapi import HTTPException

from app.exceptions.already_exist_error import PasswordAlreadyExistsError, UserBsnAlreadyExistsError, UsernameAlreadyExistsError
from app.exceptions.not_correct_error import PasswordNotCorrectError
from app.exceptions.not_found_error import NoPasswordFoundError, NoUserFoundError


def catch_user_exceptions(error: Exception) -> None:
    if isinstance(error, UserBsnAlreadyExistsError):
        raise HTTPException(status_code=404, detail="Bsn already exist")

    if isinstance(error, UsernameAlreadyExistsError):
        raise HTTPException(status_code=404, detail="Username already exist")

    if isinstance(error, PasswordAlreadyExistsError):
        raise HTTPException(status_code=404, detail="BSN for password already exist")

    if isinstance(error, NoUserFoundError):
        raise HTTPException(status_code=404, detail="User not found")

    if isinstance(error, NoPasswordFoundError):
        raise HTTPException(status_code=404, detail="No password found for user")

    if isinstance(error, PasswordNotCorrectError):
        raise HTTPException(status_code=401, detail="invalid credentials")

    raise error
