from typing import Dict
import pytest
from fastapi.testclient import TestClient

from app.main import app


@pytest.fixture
def test_client() -> TestClient:
    client = TestClient(app)
    return client


def test_create_user(test_client) -> None:
    test_user: Dict = {
        "BSN": 987654331,
        "first_name": "John",
        "middle_names": "A",
        "last_name": "Doe",
        "date_of_birth": "1980-01-01T00:00:00Z",
        "user_name": "bibbleB",
        "user_type": "Patient",
        "ice_contact_name": "Jane Doe",
        "ice_contact_phone": "+31618633898",
        "profile_picture": "http://example.com/profile.jpg",
        "create_time": "2024-11-09T00:00:00Z",
        "phone_number": "+31618633898",
        "street_name": "Main Street",
        "address_number": "123",
        "city": "Springfield",
        "postal_code": "12345",
        "province": "Groningen",
        "country_of_residence": "CountryName",
        "insurance_policy": "PolicyNumber123",
        "marital_status": "Single",
        "password": "Fomo11@",
    }

    response = test_client.post("api/user", json=test_user)
    assert response.status_code == 200
    assert response.json() == {"detail": "success"}
