import json
import re
import requests
from json_repair import repair_json

def test_model(config: dict):
    print("Проверка модели коротким запросом...")

    raw_answer = send_to_model(
        config=config,
        system_prompt="Верни только JSON.",
        user_prompt='Верни JSON: {"status":"ok"}',
        max_tokens=50
    )

    print("Тестовый ответ:")
    print(raw_answer)
    print("Модель доступна.\n")


class ModelJsonParseError(Exception):
    def __init__(self, message: str, raw_answer: str):
        super().__init__(message)
        self.raw_answer = raw_answer


def clean_model_answer(text: str) -> str:
    text = text or ""
    text = text.strip()

    text = text.split("<|im_end|>")[0]
    text = text.split("<|im_start|>")[0]
    text = text.split("<|endoftext|>")[0]

    text = re.sub(r"<think>.*?</think>", "", text, flags=re.DOTALL).strip()

    text = text.replace("```json", "")
    text = text.replace("```", "")
    text = text.strip()

    return text


def make_numbered_text(text: str) -> str:
    return "\n".join(
        f"{i + 1:03d}: {line}"
        for i, line in enumerate(text.splitlines())
    )


def extract_json_from_text(text: str) -> dict:
    raw_answer = text or ""
    cleaned = clean_model_answer(raw_answer)

    start = cleaned.find("{")

    if start == -1:
        raise ModelJsonParseError(
            "JSON не найден в ответе модели",
            raw_answer
        )

    json_text = cleaned[start:].strip()

    try:
        decoder = json.JSONDecoder()
        obj, _ = decoder.raw_decode(json_text)

        if not isinstance(obj, dict):
            raise ModelJsonParseError(
                "Ответ модели распарсен, но это не JSON-объект",
                raw_answer
            )

        return obj

    except json.JSONDecodeError:
        pass
    try:
        repaired_obj = repair_json(
            json_text,
            return_objects=True
        )

        if not isinstance(repaired_obj, dict):
            raise ValueError("После ремонта получился не JSON-объект")

        return repaired_obj

    except Exception as repair_error:
        numbered = make_numbered_text(json_text)

        raise ModelJsonParseError(
            f"Модель вернула невалидный JSON, и его не удалось восстановить: {repair_error}\n\n"
            f"Ответ модели с номерами строк:\n{numbered[:5000]}",
            raw_answer
        )

def send_to_model(
    config: dict,
    system_prompt: str,
    user_prompt: str,
    max_tokens: int | None = None
) -> str:
    base_url = config["lm_studio_base_url"].rstrip("/")

    url = f"{base_url}/chat/completions"

    payload = {
        "model": config["model_name"],
        "messages": [
            {
                "role": "system",
                "content": system_prompt
            },
            {
                "role": "user",
                "content": user_prompt
            }
        ],
        "temperature": config.get("temperature", 0.1),
        "max_tokens": max_tokens or config.get("max_tokens", 2048),
        "stream": False,
        "stop": [
            "<|im_end|>",
            "<|im_start|>",
            "<|endoftext|>"
        ]
    }

    headers = {
        "Content-Type": "application/json"
    }

    print("POST:", url)
    print("MODEL:", payload["model"])

    response = requests.post(
        url,
        headers=headers,
        json=payload,
        timeout=config.get("timeout", 180)
    )

    response.raise_for_status()

    data = response.json()

    return data["choices"][0]["message"]["content"]