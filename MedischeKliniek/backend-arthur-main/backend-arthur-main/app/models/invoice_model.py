from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class InvoiceModel(Base):
    __tablename__ = "invoice"

    invoice_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    date_issued: Mapped[datetime] = mapped_column(nullable=False)
    services_rendered: Mapped[str] = mapped_column(nullable=False)
    total_amount: Mapped[float] = mapped_column(nullable=False)
    payment_status: Mapped[int] = mapped_column(nullable=False, default=0)
    payment_method: Mapped[str] = mapped_column(nullable=False)
