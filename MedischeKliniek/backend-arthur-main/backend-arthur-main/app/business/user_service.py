from app.exceptions.already_exist_error import UserBsnAlreadyExistsError, UsernameAlreadyExistsError
from app.non_table_schemas.request_user_schema import RequestUserSchema
from app.repository.user_repository import UserRepository
from app.schemas.user_schema import UserSchema


class UserService:
    def __init__(self, user_repository: UserRepository) -> None:
        self.user_repository = user_repository

    async def create_user(self, user_request_schema: RequestUserSchema) -> dict[str, str]:
        if await self.get_user_by_bsn(user_request_schema.BSN):
            raise UserBsnAlreadyExistsError()

        if await self.get_user_by_username(user_request_schema.user_name):
            raise UsernameAlreadyExistsError()

        await self.user_repository.create_user(user_request_schema)

        return {"status": "success"}

    async def get_user_by_bsn(self, user_bsn: int) -> UserSchema | None:
        user: UserSchema | None = await self.user_repository.get_user_by_bsn(user_bsn)
        return user

    async def get_user_by_username(self, username: str) -> UserSchema | None:
        user: UserSchema | None = await self.user_repository.get_user_by_username(username)
        return user
