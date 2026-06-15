import json
from pathlib import Path


DEFAULT_CONFIG = {
    "lm_studio_base_url": "http://localhost:1234/v1",
    "lm_studio_api_key": "lm-studio",
    "model_name": "qwen3_4b_anamnesis",
    "max_tokens": 10048,
    "temperature": 0.1,
    "timeout": 180,
    "sleep_between_requests": 1.0
}


def load_or_create_config(path: str = "config.json") -> dict:
    config_path = Path(path)

    if not config_path.exists():
        config_path.write_text(
            json.dumps(DEFAULT_CONFIG, ensure_ascii=False, indent=2),
            encoding="utf-8"
        )
        print(f"Создан config.json: {config_path.resolve()}")

    with config_path.open("r", encoding="utf-8") as f:
        return json.load(f)