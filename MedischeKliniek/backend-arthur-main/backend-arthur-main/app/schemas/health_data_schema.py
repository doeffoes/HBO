from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class HealthDataSchema(BaseModel):
    data_id: PositiveInt
    patient_BSN: int = Field(ge=100000000, le=999999999)
    date_of_collection: datetime
    heart_rate: int = Field(ge=1, le=500)
    blood_pressure: PositiveInt
    cholesterol_levels: PositiveInt
    blood_sugar_levels: PositiveInt
    BMI: int = Field(ge=1, le=100)
    sleep_patterns: str = Field(max_length=500)
    step_count: PositiveInt
    caloric_intake: PositiveInt
    exercise_duration: PositiveInt
    mental_health_assessment: str = Field(max_length=500)
    dietary_habits: str = Field(max_length=500)
    substance_history: str = Field(max_length=500)
