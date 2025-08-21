from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class DentalProcedureModel(Base):
    __tablename__ = "dental_procedure"

    procedure_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    medical_professional_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    procedure_name: Mapped[str] = mapped_column(nullable=False)
    date_of_procedure: Mapped[datetime] = mapped_column(nullable=False)
    cost: Mapped[float] = mapped_column(nullable=False)
    materials_used: Mapped[str] = mapped_column()
    anesthesia_used: Mapped[str] = mapped_column()
