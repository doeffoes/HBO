from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class ReferralModel(Base):
    __tablename__ = "referral"

    referral_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    medical_professional_BSN: Mapped[int] = mapped_column(
        ForeignKey("medical_professional.BSN"), nullable=False
    )
    referred_to: Mapped[str] = mapped_column(nullable=False)
    reason_for_referral: Mapped[str] = mapped_column(nullable=False)
    date_of_referral: Mapped[datetime] = mapped_column(nullable=False)
    referral_status: Mapped[int] = mapped_column(nullable=False, default=0)
