from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class PatientModel(Base):
    __tablename__ = "patient"

    BSN: Mapped[int] = mapped_column(ForeignKey("user.BSN"), primary_key=True)
    allergies: Mapped[str] = mapped_column()
    medical_history: Mapped[str] = mapped_column(nullable=False)
    blood_type: Mapped[str] = mapped_column()
    height: Mapped[int] = mapped_column(nullable=False)
    weight: Mapped[float] = mapped_column(nullable=False)
    current_medications: Mapped[str] = mapped_column()
    smoking_status: Mapped[str] = mapped_column()
    alcohol_consumption: Mapped[str] = mapped_column()
    drug_consumption: Mapped[str] = mapped_column()
    exercise_routine: Mapped[str] = mapped_column()
    primary_physician: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    date_of_registration: Mapped[datetime] = mapped_column(nullable=False)
    family_history: Mapped[str] = mapped_column()
