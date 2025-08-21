from uuid import uuid4
import pytest
from fastapi.testclient import TestClient
from httpx._models import Response

from app.main import app

from uuid import uuid4
import pytest
from fastapi.testclient import TestClient
from httpx._models import Response

from app.main import app

client = TestClient(app)


def create_session_id() -> str:
    return str(uuid4())


@pytest.mark.parametrize("num_requests", [100])
def test_get_insurance_policy(num_requests: int) -> None:
    for _ in range(num_requests):
        random_session_id: str = create_session_id()
        client.cookies.set("SessionID", random_session_id)
        response: Response = client.get("api/dashboard/insurance")

        response_body = response.json()
        assert response.status_code == 401
        assert response_body["detail"] == "No session found or invalid session ID"
