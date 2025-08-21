from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class GpNoteModel(Base):
    __tablename__ = "gp_note"

    note_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    general_practitioner_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    date_of_note: Mapped[datetime] = mapped_column(nullable=False)
    observation_or_comment: Mapped[str] = mapped_column(nullable=False)
    next_step_or_plan: Mapped[str] = mapped_column()
