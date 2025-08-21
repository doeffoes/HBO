from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class MedicalTestModel(Base):
    __tablename__ = "medical_test"

    test_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    medical_professional_bsn: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    test_name: Mapped[str] = mapped_column(nullable=False)
    date_of_test: Mapped[datetime] = mapped_column(nullable=False)
    results: Mapped[str] = mapped_column()
    date_of_results: Mapped[datetime] = mapped_column()
    lab_information: Mapped[str] = mapped_column(nullable=False)
