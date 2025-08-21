from fastapi.responses import JSONResponse
from app.business.passwords_service import PasswordsService
from app.business.session_service import SessionService
from app.business.user_service import UserService
from app.exceptions.not_correct_error import PasswordNotCorrectError, SessionNotCreationCorrectError
from app.exceptions.handlers.catches_user import catch_user_exceptions
from app.non_table_schemas.request_user_schema import RequestUserSchema
from app.schemas.passwords_schema import PasswordsSchema
from app.schemas.user_schema import UserSchema
from app.exceptions.not_found_error import NoPasswordFoundError, NoUserFoundError
from app.non_table_schemas.request_login_schema import RequestLoginSchema
from app.utils.auth import compare_password_with_salt


class UserController:
    def __init__(self, user_service: UserService, passwords_service: PasswordsService, session_service: SessionService) -> None:
        self.user_service: UserService = user_service
        self.passwords_service: PasswordsService = passwords_service
        self.session_service: SessionService = session_service

    async def create_user(self, user_request_schema: RequestUserSchema) -> dict[str, str] | None:
        try:
            await self.user_service.create_user(user_request_schema)
            await self.passwords_service.create_password(user_request_schema)

            return {"detail": "success"}

        except Exception as error:
            catch_user_exceptions(error)

    async def get_user(self, user_bsn: int) -> UserSchema | None:
        try:
            user: UserSchema | None = await self.user_service.get_user_by_bsn(user_bsn)

            if user is None:
                raise NoUserFoundError()

            return user

        except Exception as error:
            catch_user_exceptions(error)

    async def login_user(self, login_request_schema: RequestLoginSchema) -> JSONResponse | None:
        try:
            user: UserSchema | None = await self.user_service.get_user_by_username(login_request_schema.username)
            if not user:
                raise NoUserFoundError()

            password_schema: PasswordsSchema | None = await self.passwords_service.get_password_by_bsn(user.BSN)
            if not password_schema:
                raise NoPasswordFoundError()

            if not compare_password_with_salt(login_request_schema.password, password_schema.password):
                raise PasswordNotCorrectError()

            login_result: None | dict[str, str] = await self.session_service.login(user.BSN)
            if not login_result:
                raise SessionNotCreationCorrectError()

            response: JSONResponse = JSONResponse(content=login_result)
            response.set_cookie(key="SessionID", value=login_result["SessionID"], expires=login_result["exp"])

            return response

        except Exception as error:
            catch_user_exceptions(error)
