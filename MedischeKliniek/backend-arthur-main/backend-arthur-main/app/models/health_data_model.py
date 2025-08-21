from datetime import datetime

from sqlalchemy import ForeignKey
from sqlalchemy.orm import Mapped, mapped_column

from app.models import Base


class HealthDataModel(Base):
    __tablename__ = "health_data"

    data_id: Mapped[int] = mapped_column(primary_key=True)
    patient_BSN: Mapped[int] = mapped_column(ForeignKey("patient.BSN"), nullable=False)
    date_of_collection: Mapped[datetime] = mapped_column(nullable=False)
    heart_rate: Mapped[int] = mapped_column()
    blood_pressure: Mapped[int] = mapped_column()
    cholesterol_levels: Mapped[int] = mapped_column()
    blood_sugar_levels: Mapped[int] = mapped_column()
    BMI: Mapped[float] = mapped_column()
    sleep_patterns: Mapped[str] = mapped_column()
    step_count: Mapped[int] = mapped_column()
    caloric_intake: Mapped[int] = mapped_column()
    exercise_duration: Mapped[int] = mapped_column()
    mental_health_assessment: Mapped[str] = mapped_column()
    dietary_habits: Mapped[str] = mapped_column()
    substance_history: Mapped[str] = mapped_column()
