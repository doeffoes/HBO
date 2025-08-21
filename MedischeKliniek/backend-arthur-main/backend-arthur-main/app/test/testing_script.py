from passlib.context import CryptContext
from fastapi.security import OAuth2PasswordBearer

SECRET_KEY: str = "de grote hond van de boeren is in gebruik bij de buren"
ALGORITHM: str = "HS256"
ACCESS_TOKEN_EXPIRE_MINUTES: int = 60 * 48

bcrypt_context: CryptContext = CryptContext(schemes=["bcrypt"], deprecated="auto")
oauth2_bearer: OAuth2PasswordBearer = OAuth2PasswordBearer(tokenUrl="token")


def hash_password_with_salt(password: str) -> str:
    salt: str = "1001@@@"
    hashed_password: str = bcrypt_context.hash(password + salt)
    return hashed_password


print(hash_password_with_salt("hello123"))
