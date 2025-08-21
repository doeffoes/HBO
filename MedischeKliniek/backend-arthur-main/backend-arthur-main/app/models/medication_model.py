from typing import TYPE_CHECKING, List

from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.models import Base

if TYPE_CHECKING:
    from app.models.prescription_model import PrescriptionModel


class MedicationModel(Base):
    __tablename__ = "medication"

    medication_id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(nullable=False)
    scientific_name: Mapped[str] = mapped_column(nullable=False)
    type: Mapped[str] = mapped_column(nullable=False)
    brand: Mapped[str] = mapped_column(nullable=False)
    dosage: Mapped[str] = mapped_column(nullable=False)
    amount: Mapped[int] = mapped_column(nullable=False)

    prescriptions: Mapped[List["PrescriptionModel"]] = relationship(
        "PrescriptionModel", back_populates="medication_info"
    )
