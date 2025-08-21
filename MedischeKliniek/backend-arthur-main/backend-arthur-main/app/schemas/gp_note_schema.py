from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class GpNoteSchema(BaseModel):
    note_id: PositiveInt
    patient_BSN: int = Field(ge=100000000, le=999999999)
    general_practitioner_BSN: int = Field(ge=100000000, le=999999999)
    date_of_note: datetime
    observation_or_comment: str = Field(max_length=500)
    next_step_or_plan: str = Field(max_length=500)
