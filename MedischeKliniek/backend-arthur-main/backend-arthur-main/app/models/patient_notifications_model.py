from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class PatientNotificationsModel(Base):
    __tablename__ = "patient_notifications"

    notification_id: Mapped[int] = mapped_column(primary_key=True)
    patient_bsn: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    date_of_notification: Mapped[datetime] = mapped_column(nullable=False)
    type: Mapped[str] = mapped_column(nullable=False)
    message: Mapped[str] = mapped_column(nullable=False)
