from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class MedicalRecordModel(Base):
    __tablename__ = "medical_record"

    record_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    medical_professional_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    date_of_record: Mapped[datetime] = mapped_column(nullable=False)
    diagnosis: Mapped[str] = mapped_column(nullable=False)
    treatment: Mapped[str] = mapped_column(nullable=False)
    medications_prescribed: Mapped[str] = mapped_column()
    test_results: Mapped[str] = mapped_column()
    follow_up_recommendations: Mapped[str] = mapped_column()
