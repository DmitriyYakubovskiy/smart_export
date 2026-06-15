import re
from copy import deepcopy
from typing import Any


def base_type(type_name: str) -> str:
    return type_name.replace("?", "")


def get_field_schema(schema: dict, field_name: str) -> dict | None:
    for col in schema["columns"]:
        if col.get("name") == field_name:
            return col
    return None


def build_empty_template(schema: dict) -> dict:
    template = {}

    for col in schema["columns"]:
        name = col["name"]
        col_type = col.get("type", "")

        if col_type.startswith("array"):
            template[name] = []
        else:
            template[name] = None

    return template


def add_error(error_fields: list[str], field_name: str):
    if field_name not in error_fields:
        error_fields.append(field_name)


def normalize_decimal_string(value: str) -> str:
    return re.sub(r"(?<=\d),(?=\d)", ".", value)


def normalize_number(value: Any) -> float | int | None:
    if value is None:
        return None

    if isinstance(value, bool):
        return None

    if isinstance(value, (int, float)):
        return value

    if isinstance(value, str):
        value = normalize_decimal_string(value)
        value = re.sub(r"[^\d.\-]", "", value.strip())

        if not value:
            return None

        try:
            number = float(value)
            if number.is_integer():
                return int(number)
            return number
        except ValueError:
            return None

    return None


def normalize_date(value: Any) -> str | None:
    if value is None:
        return None

    value = str(value).strip()

    if not value:
        return None

    if re.fullmatch(r"\d{2}\.\d{2}\.\d{4}", value):
        return value

    match = re.fullmatch(r"(\d{1,2})\.(\d{1,2})\.(\d{4})", value)
    if match:
        day, month, year = match.groups()
        return f"{int(day):02d}.{int(month):02d}.{year}"

    match = re.fullmatch(r"(\d{1,2})\.(\d{4})", value)
    if match:
        month, year = match.groups()
        return f"01.{int(month):02d}.{year}"

    match = re.fullmatch(r"\d{4}", value)
    if match:
        return f"01.01.{value}"

    return value


def normalize_by_type(value: Any, type_name: str) -> Any:
    if value is None:
        return None

    t = base_type(type_name)

    if t == "bool":
        if isinstance(value, bool):
            return value

        if isinstance(value, str):
            v = value.strip().lower()

            if v in ("true", "да", "есть", "1"):
                return True

            if v in ("false", "нет", "отрицает", "0"):
                return False

        return value

    if t == "int":
        number = normalize_number(value)
        if number is None:
            return value
        return int(number)

    if t == "number":
        return normalize_number(value)

    if t == "date":
        return normalize_date(value)

    if t == "string":
        if isinstance(value, str):
            return normalize_decimal_string(value).strip()
        return value

    return value


def validate_type(
    value,
    field_schema: dict,
    field_name: str,
    error_fields: list[str]
):
    # null всегда допустим как "нет данных"
    if value is None:
        return None

    type_name = field_schema.get("type", "")
    t = base_type(type_name)

    if t == "bool":
        if not isinstance(value, bool):
            add_error(error_fields, field_name)
            return None
        return value

    if t == "int":
        if isinstance(value, bool) or not isinstance(value, int):
            add_error(error_fields, field_name)
            return None
        return value

    if t == "number":
        if isinstance(value, bool) or not isinstance(value, (int, float)):
            add_error(error_fields, field_name)
            return None
        return value

    if t == "date":
        if not isinstance(value, str) or not re.fullmatch(r"\d{2}\.\d{2}\.\d{4}", value):
            add_error(error_fields, field_name)
            return None
        return value

    if t == "string":
        if not isinstance(value, str):
            add_error(error_fields, field_name)
            return None
        return value

    if t == "array_of_objects":
        if not isinstance(value, list):
            add_error(error_fields, field_name)
            return []
        return value

    return value

def validate_allowed_value(
    value,
    field_schema: dict,
    field_name: str,
    error_fields: list[str]
):
    # null всегда допустим как "нет данных"
    if value is None:
        return None

    allowed_values = field_schema.get("allowed_values")

    if not allowed_values:
        return value

    if value in allowed_values:
        return value

    can_add = field_schema.get("can_add_your_own_values", False)

    add_error(error_fields, field_name)

    if can_add:
        return value

    return None


def validate_range(
    value: Any,
    field_schema: dict,
    field_name: str,
    error_fields: list[str]
) -> Any:
    if value is None:
        return None

    min_value = field_schema.get("min_value")
    max_value = field_schema.get("max_value")

    if min_value is None and max_value is None:
        return value

    if not isinstance(value, (int, float)) or isinstance(value, bool):
        return value

    if min_value is not None and value < min_value:
        add_error(error_fields, field_name)
        return None

    if max_value is not None and value > max_value:
        add_error(error_fields, field_name)
        return None

    return value


def validate_array_of_objects(
    value: Any,
    field_schema: dict,
    field_name: str,
    error_fields: list[str]
) -> list:
    if value is None:
        return []

    if not isinstance(value, list):
        add_error(error_fields, field_name)
        return []

    items_schema = field_schema.get("items", {})
    properties = items_schema.get("properties", {})

    if not properties:
        return value

    cleaned_items = []

    for item in value:
        if not isinstance(item, dict):
            add_error(error_fields, field_name)
            continue

        cleaned_item = {}

        for prop_name, prop_schema in properties.items():
            prop_full_name = f"{field_name}.{prop_name}"
            prop_type = prop_schema.get("type", "string?")

            raw_prop_value = item.get(prop_name)
            prop_value = normalize_by_type(raw_prop_value, prop_type)

            prop_value = validate_type(
                value=prop_value,
                field_schema=prop_schema,
                field_name=prop_full_name,
                error_fields=error_fields
            )

            prop_value = validate_allowed_value(
                value=prop_value,
                field_schema=prop_schema,
                field_name=prop_full_name,
                error_fields=error_fields
            )

            prop_value = validate_range(
                value=prop_value,
                field_schema=prop_schema,
                field_name=prop_full_name,
                error_fields=error_fields
            )

            cleaned_item[prop_name] = prop_value

        cleaned_items.append(cleaned_item)

    return cleaned_items


def clean_and_validate_model_json(model_json: dict, schema: dict) -> tuple[dict, list[str]]:
    template = build_empty_template(schema)
    result = deepcopy(template)
    error_fields = []

    if not isinstance(model_json, dict):
        return result, ["root_json"]

    for field_name in result.keys():
        field_schema = get_field_schema(schema, field_name)

        if not field_schema:
            continue

        field_type = field_schema.get("type", "")
        raw_value = model_json.get(field_name, result[field_name])

        if base_type(field_type) == "array_of_objects":
            result[field_name] = validate_array_of_objects(
                value=raw_value,
                field_schema=field_schema,
                field_name=field_name,
                error_fields=error_fields
            )
            continue

        value = normalize_by_type(raw_value, field_type)

        value = validate_type(
            value=value,
            field_schema=field_schema,
            field_name=field_name,
            error_fields=error_fields
        )

        value = validate_allowed_value(
            value=value,
            field_schema=field_schema,
            field_name=field_name,
            error_fields=error_fields
        )

        value = validate_range(
            value=value,
            field_schema=field_schema,
            field_name=field_name,
            error_fields=error_fields
        )

        result[field_name] = value

    schema_fields = set(result.keys())
    extra_fields = set(model_json.keys()) - schema_fields

    for extra_field in sorted(extra_fields):
        add_error(error_fields, f"extra_field:{extra_field}")

    return result, error_fields