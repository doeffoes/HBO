from pydantic import BaseModel, Field



class RequestLoginSchema(BaseModel):
    username: str = Field(..., max_length=128)
    password: str = Field(..., max_length=128)
