from datetime import datetime

from typing import TYPE_CHECKING

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.models import Base

if TYPE_CHECKING:
    from app.models.medication_model import MedicationModel
    from app.models.user_model import UserModel


class PrescriptionModel(Base):
    __tablename__ = "prescription"

    prescription_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("user.BSN"), nullable=False)
    medical_professional_BSN: Mapped[int] = mapped_column(ForeignKey("user.BSN"), nullable=False)
    medication: Mapped[int] = mapped_column(ForeignKey("medication.medication_id"), nullable=False)
    frequency: Mapped[str] = mapped_column(nullable=False)
    duration: Mapped[str] = mapped_column(nullable=False)
    date_of_issue: Mapped[datetime] = mapped_column(nullable=False)
    pharmacy_information: Mapped[str] = mapped_column()
    start_traject: Mapped[datetime] = mapped_column()
    end_traject: Mapped[datetime] = mapped_column()

    medication_info: Mapped["MedicationModel"] = relationship("MedicationModel", back_populates="prescriptions")

    patient_info: Mapped["UserModel"] = relationship("UserModel", foreign_keys=[patient_BSN], back_populates="patient_prescriptions")
    medical_professional_info: Mapped["UserModel"] = relationship(
        "UserModel",
        foreign_keys=[medical_professional_BSN],
        back_populates="medical_professional_prescriptions",
    )
