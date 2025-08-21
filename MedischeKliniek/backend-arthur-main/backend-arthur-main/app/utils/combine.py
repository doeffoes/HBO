from typing import Dict, List, Type, cast

from pydantic import BaseModel

from app.types.dict_types import KeyContrainsDict
from app.types.var_types import PydanticSchemaVarType, SqlalchemyModelVarType


class CombineObjects:
    def __init__(
        self,
        source_objects: List[BaseModel],
        target_class: Type[PydanticSchemaVarType],
        key_mapping: Dict[str, str],
    ) -> None:
        self._source_objects: List[BaseModel] = source_objects
        self._target_class: Type[BaseModel] = target_class
        self._key_mapping: Dict[str, str] = key_mapping

        self._target_keys: List[str] = self._get_model_fields(target_class)
        self._combined_dict: Dict[str, str] = self._initialize_empty_dict(self._target_keys)

        for obj in self._source_objects:
            self._populate_dict_with_object_fields(obj)
            self._populate_dict_with_custom_mapped_fields(obj)

    def _get_model_fields(self, model: Type[BaseModel] | BaseModel) -> List[str]:
        """Retrieve the fields from the given model class or instance."""
        return list(model.model_fields.keys())

    def _initialize_empty_dict(self, keys_list: List[str]) -> Dict[str, str]:
        """Create an empty dictionary with keys initialized to empty strings."""
        return {key: "" for key in keys_list}

    def _populate_dict_with_object_fields(self, model_instance: BaseModel) -> Dict[str, str]:
        """Populate the dictionary with values from the model instance where the keys match."""
        for key in self._get_model_fields(model_instance):
            if key in self._combined_dict:
                self._combined_dict[key] = str(getattr(model_instance, key, ""))

        return self._combined_dict

    def _populate_dict_with_custom_mapped_fields(self, model_instance: BaseModel) -> Dict[str, str]:
        """Populate the dictionary using the custom key mappings provided."""
        for original_key, mapped_key in self._key_mapping.items():
            if original_key in self._get_model_fields(model_instance):
                self._combined_dict[mapped_key] = str(getattr(model_instance, original_key, ""))

        return self._combined_dict

    def combine_schemas(self) -> PydanticSchemaVarType:  # type: ignore
        """Populate the schema with the combined dictionary"""
        return cast(PydanticSchemaVarType, self._target_class(**self._combined_dict))


def combine_schemas(
    source_objects: List[BaseModel],
    target_class: Type[PydanticSchemaVarType],
    key_mapping: Dict[str, str] | None = None,
) -> PydanticSchemaVarType:
    """Combine the provided source objects into a single target object, using the provided key mapping."""

    if key_mapping is None:
        key_mapping = {}

    combine_obj = CombineObjects(source_objects, target_class, key_mapping)
    return combine_obj.combine_schemas()


def pydantic_to_model(poluted_schema: BaseModel, model_class: Type[SqlalchemyModelVarType], key_constrains: KeyContrainsDict | None = None) -> SqlalchemyModelVarType:
    schema_dict: dict = poluted_schema.model_dump()

    if key_constrains is not None:
        for key in key_constrains["delete_keys"]:
            del schema_dict[key]

    model: SqlalchemyModelVarType = model_class(**schema_dict)
    return model
