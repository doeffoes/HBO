from sqlalchemy.orm import Session

from app.models.user_model import UserModel
from app.schemas.user_schema import UserSchema
from app.utils.combine import pydantic_to_model


class UserRepository:
    def __init__(self, db: Session) -> None:
        self.db = db

    async def create_user(self, user_schema: UserSchema) -> None:
        self.db.add(pydantic_to_model(user_schema, UserModel, {"delete_keys": ["password"]}))
        self.db.commit()

    async def get_user_by_bsn(self, user_bsn: int) -> UserSchema | None:
        user_row: UserModel | None = self.db.query(UserModel).filter(UserModel.BSN == user_bsn).first()

        if user_row is None:
            return None

        return UserSchema.model_validate(user_row)

    async def get_user_by_username(self, username: str) -> UserSchema | None:
        user_row: UserModel | None = self.db.query(UserModel).filter(UserModel.user_name == username).first()

        if user_row is None:
            return None

        return UserSchema.model_validate(user_row)
