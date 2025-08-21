from typing import Annotated
from fastapi import Cookie, Depends, HTTPException
from sqlalchemy.orm import Session

from app.business.session_service import SessionService
from app.database import get_db
from app.repository.session_repository import SessionRepository
from app.schemas.session_schema import SessionSchema


async def session_cookie_to_bsn(session_id: Annotated[str | None, Cookie(alias="SessionID")], db: Session = Depends(get_db)) -> str | None:
    if not session_id:
        return None

    session_repository: SessionRepository = SessionRepository(db)
    session_service: SessionService = SessionService(session_repository)
    session_schema: SessionSchema | None = await session_service.get_session_by_session_id(session_id)

    if session_schema is None:
        raise HTTPException(status_code=401, detail="No session found or invalid session ID")

    if session_schema.is_session_expired():
        raise HTTPException(status_code=401, detail="Session expired")

    return str(session_schema.BSN)
