from app.business.session_service import SessionService
from app.controller.user_controller import UserController
from fastapi import APIRouter, Depends
from sqlalchemy.orm import Session

from app.business.passwords_service import PasswordsService
from app.business.user_service import UserService
from app.database import get_db
from app.middleware.process_cookie import session_cookie_to_bsn
from app.non_table_schemas.request_user_schema import RequestUserSchema
from app.repository.passwords_repository import PasswordsRepository
from app.repository.session_repository import SessionRepository
from app.repository.user_repository import UserRepository
from app.schemas.user_schema import UserSchema

user_router = APIRouter(
    prefix="/user",
    tags=["user"],
)


@user_router.post("/", response_model=dict[str, str])
async def create_user(user_request_schema: RequestUserSchema, db: Session = Depends(get_db)) -> dict[str, str] | None:
    session_repository: SessionRepository = SessionRepository(db)
    session_service: SessionService = SessionService(session_repository)

    password_repository: PasswordsRepository = PasswordsRepository(db)
    password_service: PasswordsService = PasswordsService(password_repository)

    user_repository: UserRepository = UserRepository(db)
    user_service: UserService = UserService(user_repository)
    user_controller: UserController = UserController(user_service, password_service, session_service)

    return await user_controller.create_user(user_request_schema)


@user_router.get("/{user_bsn}", response_model=UserSchema)
async def get_user(user_bsn: str = Depends(session_cookie_to_bsn), db: Session = Depends(get_db)) -> UserSchema | None:
    session_repository: SessionRepository = SessionRepository(db)
    session_service: SessionService = SessionService(session_repository)

    password_repository: PasswordsRepository = PasswordsRepository(db)
    password_service: PasswordsService = PasswordsService(password_repository)

    user_repository: UserRepository = UserRepository(db)
    user_service: UserService = UserService(user_repository)
    user_controller: UserController = UserController(user_service, password_service, session_service)

    return await user_controller.get_user(int(user_bsn))
