from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class MedicalProfessionalModel(Base):
    __tablename__ = "medical_professional"

    BSN: Mapped[int] = mapped_column(ForeignKey("user.BSN"), primary_key=True)
    BIG_number: Mapped[int] = mapped_column(nullable=False, unique=True)
    years_of_experience: Mapped[int] = mapped_column(nullable=False)
    degrees_and_certifications: Mapped[str] = mapped_column(nullable=False)
    license_expiry_date: Mapped[datetime] = mapped_column(nullable=False)
    languages_spoken: Mapped[str] = mapped_column(nullable=False)
    work_schedule: Mapped[str] = mapped_column()
    consultation_fee: Mapped[float] = mapped_column(nullable=False)
    availability_status: Mapped[str] = mapped_column(nullable=False)
    contact_email: Mapped[str] = mapped_column(nullable=False)
    office_phone: Mapped[str] = mapped_column(nullable=False, unique=True)
    clinic_address: Mapped[str] = mapped_column(nullable=False)
    review_rating: Mapped[float] = mapped_column(nullable=False)
    specialties: Mapped[str] = mapped_column(nullable=False)
    affiliated_clinics: Mapped[int] = mapped_column(nullable=False)
