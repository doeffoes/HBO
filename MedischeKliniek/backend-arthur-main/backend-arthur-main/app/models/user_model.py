from datetime import datetime

from sqlalchemy.orm import Mapped, mapped_column, relationship
from app.models.insurance_model import InsuranceModel
from app.models.prescription_model import PrescriptionModel
from app.models.session_model import SessionModel

from app.models import Base


class UserModel(Base):
    __tablename__ = "user"

    BSN: Mapped[int] = mapped_column(primary_key=True, autoincrement=False)
    first_name: Mapped[str] = mapped_column(nullable=False)
    middle_names: Mapped[str] = mapped_column()
    last_name: Mapped[str] = mapped_column(nullable=False)
    date_of_birth: Mapped[datetime] = mapped_column(nullable=False)
    user_name: Mapped[str] = mapped_column(nullable=False, unique=True)
    user_type: Mapped[str] = mapped_column(nullable=False)
    ice_contact_name: Mapped[str] = mapped_column()
    ice_contact_phone: Mapped[str] = mapped_column()
    profile_picture: Mapped[str] = mapped_column(nullable=False)
    create_time: Mapped[datetime] = mapped_column(nullable=False)
    last_login: Mapped[datetime] = mapped_column()
    phone_number: Mapped[str] = mapped_column(nullable=False)
    street_name: Mapped[str] = mapped_column(nullable=False)
    address_number: Mapped[str] = mapped_column(nullable=False)
    city: Mapped[str] = mapped_column(nullable=False)
    postal_code: Mapped[str] = mapped_column(nullable=False)
    province: Mapped[str] = mapped_column(nullable=False)
    country_of_residence: Mapped[str] = mapped_column(nullable=False)
    insurance_policy: Mapped[str] = mapped_column(nullable=False)
    marital_status: Mapped[str] = mapped_column()

    sessions: Mapped[list["SessionModel"]] = relationship("SessionModel", back_populates="user")
    patient_prescriptions: Mapped[list["PrescriptionModel"]] = relationship(
        "PrescriptionModel",
        foreign_keys="[PrescriptionModel.patient_BSN]",
        back_populates="patient_info",
    )
    medical_professional_prescriptions: Mapped[list["PrescriptionModel"]] = relationship(
        "PrescriptionModel",
        foreign_keys="[PrescriptionModel.medical_professional_BSN]",
        back_populates="medical_professional_info",
    )
    user_insurance: Mapped["InsuranceModel"] = relationship("InsuranceModel", foreign_keys="[InsuranceModel.BSN]", back_populates="user")
