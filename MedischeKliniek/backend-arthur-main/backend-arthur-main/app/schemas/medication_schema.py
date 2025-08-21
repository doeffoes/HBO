from pydantic import BaseModel, ConfigDict, Field, PositiveInt


class MedicationSchema(BaseModel):
    medication_id: int = Field(None)
    name: str = Field(..., max_length=255)
    scientific_name: str = Field(..., max_length=255)
    type: str = Field(..., max_length=255)
    brand: str = Field(..., max_length=255)
    dosage: str = Field(..., max_length=255)
    amount: PositiveInt

    model_config = ConfigDict(from_attributes=True)
