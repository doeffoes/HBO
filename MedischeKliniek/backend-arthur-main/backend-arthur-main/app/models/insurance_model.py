from sqlalchemy import ForeignKey
from app.models import Base
from datetime import datetime
from typing import TYPE_CHECKING

from sqlalchemy.orm import Mapped, mapped_column, relationship

if TYPE_CHECKING:
    from app.models.user_model import UserModel


class InsuranceModel(Base):
    __tablename__ = "insurance"

    BSN: Mapped[int] = mapped_column(ForeignKey("user.BSN"), primary_key=True, nullable=False, autoincrement=False)
    policy_number: Mapped[str] = mapped_column(nullable=False, unique=True)
    provider_name: Mapped[str] = mapped_column(nullable=False)
    coverage_description: Mapped[str | None] = mapped_column(nullable=True)
    start_date: Mapped[datetime] = mapped_column(nullable=False)
    end_date: Mapped[datetime | None] = mapped_column(nullable=True)

    user: Mapped["UserModel"] = relationship("UserModel", back_populates="user_insurance")
