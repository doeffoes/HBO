from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class HealthAnalyticsReportModel(Base):
    __tablename__ = "health_analytics_report"

    report_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    generated_date: Mapped[datetime] = mapped_column(nullable=False)
    analysis_summary: Mapped[str] = mapped_column(nullable=False)
    health_risk_prediction: Mapped[str] = mapped_column()
    recommendations: Mapped[str] = mapped_column()
