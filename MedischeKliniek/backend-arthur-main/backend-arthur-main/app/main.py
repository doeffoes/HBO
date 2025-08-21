from fastapi import FastAPI
from app.router import api_router

from fastapi.middleware.cors import CORSMiddleware

app = FastAPI()
app.include_router(api_router)


origins = [
    "http://localhost",
    "http://localhost:4200",
    "https://localhost",
    "https://localhost:4200",
]

app.add_middleware(
    CORSMiddleware,
    allow_origins=origins,
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)
