from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class HealthAnalyticsReportSchema(BaseModel):
    report_id: PositiveInt
    patient_BSN: int = Field(ge=100000000, le=999999999)
    generated_date: datetime
    analysis_summary: str = Field(max_length=500)
    health_risk_prediction: str = Field(max_length=500)
    recommendations: str = Field(max_length=500)
