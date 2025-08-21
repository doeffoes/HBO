from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class ClinicModel(Base):
    __tablename__ = "clinic"

    clinic_id: Mapped[int] = mapped_column(primary_key=True)
    clinic_name: Mapped[str] = mapped_column(nullable=False)
    address: Mapped[str] = mapped_column(nullable=False)
    contact_information: Mapped[str] = mapped_column(nullable=False)
    specialties_offered: Mapped[str] = mapped_column(nullable=False)
