from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class AppointmentModel(Base):
    __tablename__ = "appointment"

    appointment_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    medical_professional_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    appointment_date_and_time: Mapped[datetime] = mapped_column(nullable=False)
    clinic_location: Mapped[str] = mapped_column(nullable=False)
    reason_for_visit: Mapped[str] = mapped_column(nullable=False)
    notes_or_observations: Mapped[str] = mapped_column()
    status: Mapped[str] = mapped_column(nullable=False)
