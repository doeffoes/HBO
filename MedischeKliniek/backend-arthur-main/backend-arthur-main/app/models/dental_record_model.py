from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class DentalRecordModel(Base):
    __tablename__ = "dental_record"

    record_id: Mapped[int] = mapped_column(primary_key=True)
    patient_bsn: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    medical_professional_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    date_of_record: Mapped[datetime] = mapped_column(nullable=False)
    dental_diagnosis: Mapped[str] = mapped_column(nullable=False)
    treatment_provided: Mapped[str] = mapped_column()
    teeth_cleaned: Mapped[int] = mapped_column(nullable=False)
    x_ray_results: Mapped[str] = mapped_column()
    next_dental_appointment: Mapped[datetime] = mapped_column()
