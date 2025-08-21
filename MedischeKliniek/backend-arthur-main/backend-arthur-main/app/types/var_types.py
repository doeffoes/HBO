from typing import TypeVar

from pydantic import BaseModel
from app.models import Base


PydanticSchemaVarType = TypeVar("PydanticSchemaVarType", bound=BaseModel)
SqlalchemyModelVarType = TypeVar("SqlalchemyModelVarType", bound=Base)
