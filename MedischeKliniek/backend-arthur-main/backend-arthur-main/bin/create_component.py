import os
import sys


def write_files(files_content: dict) -> None:
    for folder_path, file_information in files_content.items():
        file_name = file_information[0]
        content = file_information[1]

        file_path = os.path.join(folder_path, file_name)
        with open(file_path, "w") as file:
            file.write(content)


def get_sys_args() -> list:
    if len(sys.argv) < 2:
        exit("Please enter a valid name for the component")

    folder_names = sys.argv
    folder_names.pop(0)

    return folder_names


# ----------------------------------------------------------------------------------------


folder_names: list = get_sys_args()


for folder_name in folder_names:
    snake_case_folder: str = folder_name.replace("-", "_").lower()
    camel_case_folder: str = folder_name.title().replace("-", "")
    sentence_case_folder: str = folder_name.replace("-", "")

    api_path: str = os.path.join("app/api")
    business_path: str = os.path.join("app/business")
    models_path: str = os.path.join("app/models")
    repository_path: str = os.path.join("app/repository")
    schemas_path: str = os.path.join("app/schemas")

    api_py_content = f"""from fastapi import APIRouter

from ..schemas.{snake_case_folder}_schema import {camel_case_folder}Schema

{snake_case_folder}_router = APIRouter(
    prefix="/{sentence_case_folder}",
    tags=["{sentence_case_folder}"],
)


@{snake_case_folder}_router.post("/")
async def create_{snake_case_folder}({snake_case_folder}_schema: {camel_case_folder}Schema):
    print({snake_case_folder}_schema)
    return {snake_case_folder}_schema
"""

    schema_py_content = f"""from pydantic import BaseModel, constr, Field, field_validator


class {camel_case_folder}Schema(BaseModel):
    pass
"""
    # Empty content for these files
    model_py_content = f"""from sqlalchemy import Column, Integer, String, ForeignKey, Text, DateTime, Date, DECIMAL
from app.models import Base





class {camel_case_folder}Model(Base):
    __tablename__ = ""
"""

    business_py_content = f"""from ..models.{snake_case_folder}_model import {camel_case_folder}Model
from..repository.{snake_case_folder}_repository import {camel_case_folder}Repository


class {camel_case_folder}Service:
    def __init__(self, repository: {camel_case_folder}Repository):
        self.repository = repository

    async def create_{snake_case_folder}(self, {snake_case_folder}_model: {camel_case_folder}Model):
         await self.repository.create_{snake_case_folder}({snake_case_folder}_model)
"""

    repository_py_content = f"""from ..models.{snake_case_folder}_model import {camel_case_folder}Model
from sqlalchemy.orm import Session


class {camel_case_folder}Repository:
    def __init__(self, db: Session):
        self.db = db

    async def create_{snake_case_folder}(self, {snake_case_folder}_model: {camel_case_folder}Model):
         self.db.add({snake_case_folder}_model)
         self.db.commit()
"""

    # Dictionary of files and their contents
    files_content = {
        api_path: [f"{snake_case_folder}_api.py", api_py_content],
        schemas_path: [f"{snake_case_folder}_schema.py", schema_py_content],
        models_path: [f"{snake_case_folder}_model.py", model_py_content],
        repository_path: [f"{snake_case_folder}_repository.py", repository_py_content],
        business_path: [f"{snake_case_folder}_service.py", business_py_content],
    }

    write_files(files_content)
    print(f"Folder '{sentence_case_folder}' and files created successfully in app/")

    main_py_path = "app/main.py"

    with open(main_py_path, "r") as file:
        main_py_content = file.readlines()

    # # Define the new import and router inclusion
    import_statement = (
        f"from api.{snake_case_folder}_api import {snake_case_folder}_router\n"
    )
    router_inclusion = f"app.include_router({snake_case_folder}_router)\n"

    import_exists = any(import_statement.strip() in line for line in main_py_content)
    router_exists = any(router_inclusion.strip() in line for line in main_py_content)

    if not import_exists:
        main_py_content.insert(2, import_statement)

    if not router_exists:
        main_py_content.append("\n" + router_inclusion)

    with open(main_py_path, "w") as file:
        file.writelines(main_py_content)

    print(f"Updated 'main.py' with the import and router for '{snake_case_folder}'")
