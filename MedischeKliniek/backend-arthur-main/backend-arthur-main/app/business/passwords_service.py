from app.exceptions.already_exist_error import PasswordAlreadyExistsError
from app.schemas.passwords_schema import PasswordsSchema
from app.repository.passwords_repository import PasswordsRepository
from app.non_table_schemas.request_user_schema import RequestUserSchema


class PasswordsService:
    def __init__(self, repository: PasswordsRepository) -> None:
        self.repository = repository

    async def create_password(self, user_request_schema: RequestUserSchema) -> None:
        if await self.get_password_by_bsn(user_request_schema.BSN):
            raise PasswordAlreadyExistsError()

        schema_password: PasswordsSchema = PasswordsSchema(user_id=user_request_schema.BSN, password=user_request_schema.password)
        await self.repository.create_password(schema_password)

    async def get_password_by_bsn(self, user_bsn: int) -> PasswordsSchema | None:
        password_schema: PasswordsSchema | None = await self.repository.get_password_by_bsn(user_bsn)
        return password_schema
