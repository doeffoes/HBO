from fastapi import Depends, HTTPException
import pytest
from fastapi.testclient import TestClient
from unittest.mock import AsyncMock
from app.database import get_db
from app.main import app
from app.business.session_service import SessionService
from app.middleware.process_cookie import session_cookie_to_bsn
from app.schemas.session_schema import SessionSchema


@pytest.fixture
def client_with_cookie() -> TestClient:
    client = TestClient(app)
    client.cookies.set("SessionID", "valid-session-id")
    return client


@pytest.fixture
def mock_session_service():
    session_service_mock = AsyncMock(spec=SessionService)
    session_service_mock.get_session_by_session_id.return_value = SessionSchema(
        BSN=123456789,
        session_id="valid-session-id",
    )
    return session_service_mock


def override_session_service(mock_session_service):
    async def override_dependency(session_id: str, db=Depends(get_db)):
        session_schema = await mock_session_service.get_session_by_session_id(session_id)
        if session_schema.is_session_expired():
            raise HTTPException(status_code=401, detail="Session expired")
        return str(session_schema.BSN)

    return override_dependency


def test_get_prescription_based_on_name(client_with_cookie, mock_session_service) -> None:
    app.dependency_overrides[session_cookie_to_bsn] = override_session_service(mock_session_service)

    search_text_parameter: str = "para"
    page_parameter: int = 1
    limit_parameter: int = 10

    session_id = "valid-session-id"
    response = client_with_cookie.get(f"api/dashboard/prescription?limit={limit_parameter}&page={page_parameter}&search={search_text_parameter}&session_id={session_id}")

    print(response.status_code, response.json())
    assert response.status_code == 200
    assert response.json() == [
        {
            "name": "Paracetamol",
            "type": "Analgesic",
            "brand": "Tylenol",
            "dosage": "500mg",
            "amount": 150,
            "scientific_name": "Acetaminophen",
            "frequency": "Once a day",
            "duration": "7 days",
            "date_of_issue": "2024-10-18T00:00:00",
            "pharmacy_information": "Local Pharmacy",
            "start_traject": "2024-10-18T00:00:00",
            "end_traject": "2024-10-25T00:00:00",
            "first_name_medical_professional": "Alice",
            "middle_names_medical_professional": "B.",
            "last_name_medical_professional": "Smith",
        }
    ]

    app.dependency_overrides = {}
