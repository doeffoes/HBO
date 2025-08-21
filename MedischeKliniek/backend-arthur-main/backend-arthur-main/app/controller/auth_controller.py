from app.exceptions.not_correct_error import JwtNotCorrectError

from app.exceptions.handlers.catches_auth import catch_auth_exceptions
from app.types.dict_types import JwtDict
from app.utils.auth import verify_jwt


class AuthController:
    def __init__(self):
        pass

    async def verify_jwt(self, token: str) -> dict[str, str] | None:
        try:
            reponse: JwtDict | None = verify_jwt(token)
            if not reponse:
                raise JwtNotCorrectError()

            return {"detail": "Token is valid"}

        except Exception as error:
            catch_auth_exceptions(error)
