from sqlalchemy.orm import Session

from app.schemas.passwords_schema import PasswordsSchema
from app.utils.combine import pydantic_to_model
from ..models.passwords_model import PasswordsModel


class PasswordsRepository:
    def __init__(self, db: Session) -> None:
        self.db = db

    async def create_password(self, password_schema: PasswordsSchema) -> None:
        self.db.add(pydantic_to_model(password_schema, PasswordsModel))
        self.db.commit()

    async def get_password_by_bsn(self, user_bsn: int) -> PasswordsSchema | None:
        password_row: PasswordsModel | None = self.db.query(PasswordsModel).filter(PasswordsModel.user_id == user_bsn).first()

        if password_row is None:
            return None

        return PasswordsSchema.model_validate(password_row)
