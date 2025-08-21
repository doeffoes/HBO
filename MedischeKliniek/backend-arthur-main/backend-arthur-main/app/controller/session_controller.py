from app.business.session_service import SessionService
from app.exceptions.handlers.catches_session import catch_session_exceptions


class SessionController:
    def __init__(self, session_service: SessionService) -> None:
        self.session_service: SessionService = session_service

    async def check_session(self, session_id) -> bool | None:
        try:
            valid_session: bool = await self.session_service.check_session_id(session_id)
            return valid_session

        except Exception as error:
            catch_session_exceptions(error)
