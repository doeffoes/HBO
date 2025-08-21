from app.exceptions.not_correct_error import SessionNotCreationCorrectError
from app.schemas.session_schema import SessionSchema
from app.repository.session_repository import SessionRepository


class SessionService:
    def __init__(self, session_repository: SessionRepository):
        self.session_repository: SessionRepository = session_repository

    async def create_session(self, session_schema: SessionSchema) -> None | dict[str, str]:
        result: dict[str, str] | None = await self.session_repository.create_session(session_schema)
        if result is None:
            raise SessionNotCreationCorrectError()

        return result

    async def check_session_id(self, session_id: str | None) -> bool:
        if session_id is None:
            return False

        session_schema: SessionSchema | None = await self.get_session_by_session_id(session_id)
        if session_schema is None:
            return False

        if session_schema.is_session_expired():
            return False

        return True

    async def delete_session_by_bsn(self, session_schema: SessionSchema) -> None | dict[str, str]:
        result: dict[str, str] | None = await self.session_repository.delete_session_by_bsn(str(session_schema.BSN))
        return result

    async def get_session_by_session_id(self, session_id: str) -> None | SessionSchema:
        session_schema: SessionSchema | None = await self.session_repository.get_session_by_session_id(session_id)
        return session_schema

    async def get_session_by_bsn(self, user_bsn: str) -> None | SessionSchema:
        session_schema: SessionSchema | None = await self.session_repository.get_session_by_bsn(user_bsn)
        return session_schema

    async def login(self, user_bsn: int) -> None | dict[str, str]:
        session_schema: SessionSchema = SessionSchema(BSN=user_bsn)

        if await self.get_session_by_bsn(str(user_bsn)):
            result: None | dict[str, str] = await self.delete_session_by_bsn(session_schema)

        result: None | dict[str, str] = await self.create_session(session_schema)

        if result is None:
            return None

        else:
            return {"SessionID": session_schema.session_id, "exp": session_schema.session_end.strftime("%a, %d-%b-%Y %H:%M:%S GMT")}
