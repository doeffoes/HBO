from pydantic_settings import BaseSettings, SettingsConfigDict
import os


class Settings(BaseSettings):
    DEBUG: bool = True

    DRIVER_NAME: str = ""
    SERVER_NAME: str = ""
    DATABASE_NAME: str = ""

    @property
    def SQLALCHEMY_DATABASE_URL(self) -> str:
        if os.getenv("ENV_TESTING") != "True":
            return f"mssql+pyodbc://{self.SERVER_NAME}/{self.DATABASE_NAME}" f"?driver={self.DRIVER_NAME}&trusted_connection=yes"
        else:
            return "sqlite:///./test.db"

    model_config = SettingsConfigDict(env_file=".env")


settings = Settings()
