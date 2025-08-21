from datetime import datetime
from typing import TYPE_CHECKING

from sqlalchemy.orm import Mapped, mapped_column, relationship
from sqlalchemy import ForeignKey

from app.models import Base

if TYPE_CHECKING:
    from app.models.user_model import UserModel


class SessionModel(Base):
    __tablename__ = "session"
    session_id: Mapped[str] = mapped_column(primary_key=True, nullable=False)
    BSN: Mapped[str] = mapped_column(ForeignKey("user.BSN"), nullable=False)
    session_end: Mapped[datetime] = mapped_column(nullable=False)

    user: Mapped["UserModel"] = relationship("UserModel", back_populates="sessions")
