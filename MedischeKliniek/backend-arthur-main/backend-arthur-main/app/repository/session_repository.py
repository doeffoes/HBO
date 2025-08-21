from sqlalchemy.orm import Session

from app.models.session_model import SessionModel
from app.schemas.session_schema import SessionSchema
from app.utils.combine import pydantic_to_model


class SessionRepository:
    def __init__(self, db: Session) -> None:
        self.db: Session = db

    async def create_session(self, session_schema: SessionSchema) -> None | dict[str, str]:
        self.db.add(pydantic_to_model(session_schema, SessionModel))
        self.db.commit()

        return {"detail": "succes"}

    async def get_session_by_session_id(self, session_id: str) -> SessionSchema | None:
        session_row: SessionModel | None = self.db.query(SessionModel).filter(SessionModel.session_id == session_id).first()

        if session_row is None:
            return None

        return SessionSchema.model_validate(session_row)

    async def get_session_by_bsn(self, user_bsn: str) -> SessionSchema | None:
        session_row: SessionModel | None = self.db.query(SessionModel).filter(SessionModel.BSN == user_bsn).first()

        if session_row is None:
            return None

        return SessionSchema.model_validate(session_row)

    async def delete_session_by_bsn(self, user_bsn: str) -> dict[str, str] | None:
        session_row: SessionModel | None = self.db.query(SessionModel).filter(SessionModel.BSN == user_bsn).first()
        if not session_row:
            return None

        self.db.delete(session_row)
        self.db.commit()

        return {"detail": "succes"}
