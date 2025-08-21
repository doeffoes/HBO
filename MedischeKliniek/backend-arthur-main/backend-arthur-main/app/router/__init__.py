from fastapi import APIRouter

from .auth_api import auth_router
from .medical_professional_api import medical_professional_router
from .medication_api import medication_router
from .prescription_api import prescription_router
from .user_api import user_router
from .account_api import account_router
from .insurance_api import insurance_router


api_router: APIRouter = APIRouter(prefix="/api")

api_router.include_router(medical_professional_router)
api_router.include_router(prescription_router)
api_router.include_router(user_router)
api_router.include_router(auth_router)
api_router.include_router(account_router)
api_router.include_router(medication_router)
api_router.include_router(insurance_router)
