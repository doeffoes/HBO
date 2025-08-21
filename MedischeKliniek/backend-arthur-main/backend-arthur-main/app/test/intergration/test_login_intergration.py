import pytest

from app.business.session_service import SessionService
from app.database import get_db
from app.repository.session_repository import SessionRepository


@pytest.fixture
def setup_service() -> SessionService:
    db = next(get_db())

    session_repository = SessionRepository(db)

    return SessionService(
        session_repository=session_repository,
    )


@pytest.mark.asyncio
async def test_create_user_integration(setup_service: SessionService) -> None:
    user_service: SessionService = setup_service

    response: None | dict[str, str] = await user_service.login(123456789)
    assert response is not None
