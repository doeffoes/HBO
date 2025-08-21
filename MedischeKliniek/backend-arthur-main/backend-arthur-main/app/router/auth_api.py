from fastapi import APIRouter, Depends

from app.controller.auth_controller import AuthController
from app.utils.auth import oauth2_bearer


auth_router = APIRouter(
    prefix="/auth",
    tags=["auth"],
)


@auth_router.get("/verify", response_model=dict[str, str] | None)
async def verify_jwt(token: str = Depends(oauth2_bearer)) -> dict[str, str] | None:
    auth_controller: AuthController = AuthController()
    return await auth_controller.verify_jwt(token)
