from datetime import datetime
import pytest

from app.exceptions.already_exist_error import UserBsnAlreadyExistsError
from app.non_table_schemas.request_user_schema import RequestUserSchema
from app.business.user_service import UserService
from app.database import get_db
from app.repository.user_repository import UserRepository


@pytest.fixture
def setup_service() -> UserService:
    db = next(get_db())

    user_repository = UserRepository(db)

    return UserService(
        user_repository=user_repository,
    )


@pytest.mark.asyncio
async def test_create_user_integration(setup_service) -> None:
    service = setup_service
    user_request_schema: RequestUserSchema = RequestUserSchema(
        BSN=987654321,
        first_name="Alice",
        middle_names="B.",
        last_name="Smith",
        date_of_birth=datetime(1985, 5, 15),
        user_name="alice_smith",
        user_type="Medical Professional",
        ice_contact_name="Bob Smith",
        ice_contact_phone="+31618633876",
        profile_picture="default_profile.jpg",
        create_time=datetime.now(),
        last_login=None,
        phone_number="+31618633816",
        street_name="Health Avenue",
        address_number="456",
        city="Rotterdam",
        postal_code="3000AB",
        province="Zuid-Holland",
        country_of_residence="Netherlands",
        insurance_policy="NL987654321",
        marital_status="Married",
        password="testpassword",
    )
    try:
        await service.create_user(user_request_schema)
        pytest.fail("user creation should raise error")
    except Exception as error:
        assert isinstance(error, UserBsnAlreadyExistsError)
