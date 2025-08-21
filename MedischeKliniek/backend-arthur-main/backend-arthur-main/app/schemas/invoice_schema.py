from datetime import datetime

from pydantic import BaseModel, Field, PositiveInt


class InvoiceSchema(BaseModel):
    invoice_id: PositiveInt
    patient_bsn: int = Field(ge=100000000, le=999999999)
    date_issued: datetime
    services_rendered: str = Field(max_length=500)
    total_amount: int
    payment_status: str = Field(max_length=200)
    payment_method: str = Field(max_length=200)
