from datetime import datetime, timedelta, timezone
from typing import cast
from passlib.context import CryptContext
from app.types.dict_types import JwtDict
from fastapi.security import OAuth2PasswordBearer
from jose import jwt, JWTError


SECRET_KEY: str = "de grote hond van de boeren is in gebruik bij de buren"
ALGORITHM: str = "HS256"
ACCESS_TOKEN_EXPIRE_MINUTES: int = 60 * 48

bcrypt_context: CryptContext = CryptContext(schemes=["bcrypt"], deprecated="auto")
oauth2_bearer: OAuth2PasswordBearer = OAuth2PasswordBearer(tokenUrl="token")


def hash_password_with_salt(password: str) -> str:
    salt: str = "1001@@@"
    hashed_password: str = bcrypt_context.hash(password + salt)
    return hashed_password


def compare_password_with_salt(password: str, hashed_password: str) -> bool:
    salt: str = "1001@@@"
    return bcrypt_context.verify(password + salt, hashed_password)


def create_access_token(bsn: str) -> str:
    jwt_dict: JwtDict = {"sub": bsn, "exp": datetime.now(timezone.utc) + timedelta(minutes=ACCESS_TOKEN_EXPIRE_MINUTES)}
    encoded_jwt: str = jwt.encode(dict(jwt_dict), SECRET_KEY, algorithm=ALGORITHM)
    return encoded_jwt


def verify_jwt(token: str) -> JwtDict | None:
    try:
        payload: JwtDict = cast(JwtDict, jwt.decode(token, SECRET_KEY, algorithms=[ALGORITHM]))
        BSN: str | None = payload.get("sub")

        if not BSN:
            return None

        return payload

    except JWTError:
        return None
