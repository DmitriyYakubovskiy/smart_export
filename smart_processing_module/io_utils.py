import json
from pathlib import Path
from typing import Any


def load_json(path: str) -> Any:
    with open(path, "r", encoding="utf-8") as f:
        return json.load(f)


def save_json(data: Any, path: str):
    Path(path).write_text(
        json.dumps(data, ensure_ascii=False, indent=2),
        encoding="utf-8"
    )


def load_patients(path: str) -> list[dict]:
    data = load_json(path)

    if isinstance(data, dict) and "patients" in data:
        return data["patients"]

    if isinstance(data, list):
        return data

    raise ValueError("Входной JSON должен быть {'patients': [...]} или массивом пациентов [...]")


def load_schema(path: str) -> dict:
    schema = load_json(path)

    if "columns" not in schema or not isinstance(schema["columns"], list):
        raise ValueError("В схеме должно быть поле 'columns' со списком колонок")

    return schema