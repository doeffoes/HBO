from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class PatientMessagesModel(Base):
    __tablename__ = "patient_messages"

    message_id: Mapped[int] = mapped_column(primary_key=True)
    patient_bsn: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    medical_professional_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    date_send: Mapped[datetime] = mapped_column(nullable=False)
    message_content: Mapped[str] = mapped_column(nullable=False)
    reply_status: Mapped[int] = mapped_column(nullable=False)
