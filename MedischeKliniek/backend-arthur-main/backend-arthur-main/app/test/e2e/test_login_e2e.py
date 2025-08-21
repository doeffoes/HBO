import pytest
from fastapi.testclient import TestClient

from app.main import app


@pytest.fixture
def client() -> TestClient:
    client = TestClient(app)
    return client


def test_login(client: TestClient) -> None:
    json_login = {
        "username": "john_doe",
        "password": "hello123",
    }

    response = client.post("api/account/login", json=json_login)

    assert response.status_code == 200
    assert isinstance(response.json().get("SessionID"), str)
    assert isinstance(response.json().get("exp"), str)


def test_login_fail(client: TestClient) -> None:
    json_login = {
        "username": "john_doe",
        "password": "wrong_password",
    }

    response = client.post("api/account/login", json=json_login)

    assert response.status_code == 401
    assert response.json() == {"detail": "invalid credentials"}
