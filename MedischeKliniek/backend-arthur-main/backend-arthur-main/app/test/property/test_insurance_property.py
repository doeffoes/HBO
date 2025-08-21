from uuid import uuid4
from hypothesis import given
from hypothesis.strategies import text, integers
from fastapi import Depends, HTTPException, Request
from fastapi.testclient import TestClient
from unittest.mock import AsyncMock
from app.database import get_db
from app.main import app
from app.business.session_service import SessionService
from app.middleware.process_cookie import session_cookie_to_bsn
from app.schemas.session_schema import SessionSchema
from app.non_table_schemas.response_insurance_policy import ReponseInsurancePolicySchema
from httpx._models import Response
import pytest
from datetime import datetime
from hypothesis import settings


def create_session_id() -> str:
    return str(uuid4())


@pytest.fixture(scope="session")
def mock_session_service():
    session_service_mock = AsyncMock(spec=SessionService)
    session_service_mock.get_session_by_session_id.return_value = SessionSchema(
        BSN=123456789,
        session_id="valid-session-id",
    )
    return session_service_mock


def override_session_service(mock_session_service):
    async def override_dependency(request: Request, db=Depends(get_db)):
        session_id = request.cookies.get("SessionID")
        if not session_id:
            raise HTTPException(status_code=400, detail="SessionID cookie missing")
        session_schema = await mock_session_service.get_session_by_session_id(session_id)
        if session_schema.is_session_expired():
            raise HTTPException(status_code=401, detail="Session expired")
        return str(session_schema.BSN)

    return override_dependency


def test_get_insurance_policy_property(mock_session_service) -> None:
    app.dependency_overrides[session_cookie_to_bsn] = override_session_service(mock_session_service)

    client: TestClient = TestClient(app)
    client.cookies.set("SessionID", "valid-session-id")

    response: Response = client.get("api/dashboard/insurance")
    response_body: dict = response.json()

    assert response.status_code == 200
    assert "first_name" in response_body
    assert "middle_names" in response_body
    assert "last_name" in response_body
    assert "BSN" in response_body
    assert "policy_number" in response_body
    assert "provider_name" in response_body
    assert "coverage_description" in response_body
    assert "start_date" in response_body
    assert "end_date" in response_body

    assert isinstance(response_body, dict)
    assert isinstance(response_body["first_name"], str)
    assert isinstance(response_body["middle_names"], str)
    assert isinstance(response_body["last_name"], str)
    assert isinstance(int(response_body["BSN"]), int)
    assert isinstance(response_body["policy_number"], str)
    assert isinstance(response_body["provider_name"], str)
    assert isinstance(response_body["coverage_description"], str)
    assert isinstance(datetime.fromisoformat(response_body["start_date"]), datetime)
    assert isinstance(datetime.fromisoformat(response_body["end_date"]), datetime)

    reponse_schema: ReponseInsurancePolicySchema = ReponseInsurancePolicySchema(**response_body)
    assert isinstance(reponse_schema, ReponseInsurancePolicySchema)


@given(session_id=text(min_size=36, max_size=36), bsn=integers(min_value=100000000, max_value=999999999))
@settings(max_examples=1)
def test_get_insurance_policy_property_with_hypothesis(session_id, bsn, mock_session_service):
    mock_session_service.get_session_by_session_id.return_value = SessionSchema(
        BSN=bsn,
        session_id=session_id,
    )

    app.dependency_overrides[session_cookie_to_bsn] = override_session_service(mock_session_service)

    client: TestClient = TestClient(app)
    client.cookies.set("SessionID", session_id)

    response: Response = client.get("api/dashboard/insurance")

    if bsn == 123456789:
        assert response.status_code == 200
    else:
        assert response.status_code == 401 or response.status_code == 404
