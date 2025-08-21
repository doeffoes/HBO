from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class PasswordsModel(Base):
    __tablename__ = "passwords"

    user_id: Mapped[int] = mapped_column(ForeignKey("user.BSN"), primary_key=True)
    password: Mapped[str] = mapped_column(nullable=False)
    current: Mapped[int] = mapped_column(nullable=False, default=1)
