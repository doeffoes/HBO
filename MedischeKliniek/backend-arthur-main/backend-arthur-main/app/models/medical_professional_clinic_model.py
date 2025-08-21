from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class MedicalProfessionalClinicModel(Base):
    __tablename__ = "medical_professional_clinic"

    medical_professional_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), primary_key=True
    )
    clinic_id: Mapped[int] = mapped_column(
        ForeignKey("clinic.clinic_id"), primary_key=True
    )
