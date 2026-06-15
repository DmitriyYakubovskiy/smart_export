import json
from pathlib import Path


def read_prompt_file(path: str | Path) -> str:
    return Path(path).read_text(encoding="utf-8").strip()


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


def build_schema_prompt(schema: dict) -> str:
    lines = []

    for col in schema["columns"]:
        name = col.get("name")
        col_type = col.get("type")
        description = col.get("description", "")

        line = f"- {name}: {col_type}. {description}"

        allowed_values = col.get("allowed_values")
        if allowed_values:
            line += f" Допустимые значения: {allowed_values}"

        can_add = col.get("can_add_your_own_values")
        if can_add is not None:
            line += f" can_add_your_own_values: {can_add}"

        lines.append(line)

    return "\n".join(lines)


def render_user_prompt(
    user_prompt_template: str,
    anamnesis_text: str,
) -> str:
    return user_prompt_template.replace(
        "{anamnesis_text}",
        anamnesis_text
    ).strip()