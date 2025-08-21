from typing import Annotated
from fastapi import APIRouter, Cookie, Depends
from fastapi.responses import JSONResponse
from sqlalchemy.orm import Session

from app.business.passwords_service import PasswordsService
from app.business.session_service import SessionService
from app.business.user_service import UserService
from app.controller.session_controller import SessionController
from app.controller.user_controller import UserController
from app.database import get_db
from app.non_table_schemas.request_login_schema import RequestLoginSchema
from app.repository.passwords_repository import PasswordsRepository
from app.repository.session_repository import SessionRepository
from app.repository.user_repository import UserRepository


account_router = APIRouter(
    prefix="/account",
    tags=["account"],
)


@account_router.post("/login", response_model=None)
async def login_user(login_request_schema: RequestLoginSchema, db: Session = Depends(get_db)) -> JSONResponse | None:
    session_repository: SessionRepository = SessionRepository(db)
    session_service: SessionService = SessionService(session_repository)

    password_repository: PasswordsRepository = PasswordsRepository(db)
    password_service: PasswordsService = PasswordsService(password_repository)

    user_repository: UserRepository = UserRepository(db)
    user_service: UserService = UserService(user_repository)
    user_controller: UserController = UserController(user_service, password_service, session_service)

    return await user_controller.login_user(login_request_schema)


@account_router.get("/check-session", response_model=None)
async def check_session(session_id: Annotated[str | None, Cookie(alias="SessionID")] = None, db: Session = Depends(get_db)) -> bool | None:
    session_repository: SessionRepository = SessionRepository(db)
    session_service: SessionService = SessionService(session_repository)
    session_controller: SessionController = SessionController(session_service)
    return await session_controller.check_session(session_id)
