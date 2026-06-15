import time
from pathlib import Path

import requests

from config import load_or_create_config
from io_utils import load_patients, load_schema, save_json
from lm_studio import test_model, send_to_model, extract_json_from_text, ModelJsonParseError
from prompts import read_prompt_file, render_user_prompt
from schema_validation import clean_and_validate_model_json


# =========================
# ПУТИ
# =========================

BASE_DIR = Path(__file__).resolve().parent

INPUT_DIR = BASE_DIR / "input"
OUTPUT_DIR = BASE_DIR / "output"
PROMPTS_DIR = BASE_DIR / "prompts"

OUTPUT_DIR.mkdir(exist_ok=True)

CONFIG_FILE = BASE_DIR / "config.json"

INPUT_JSON_FILE = INPUT_DIR / "anamneses.json"
SCHEMA_FILE = INPUT_DIR / "schema_table_iter_3_clean.json"

SYSTEM_PROMPT_FILE = PROMPTS_DIR / "system_prompt.txt"
USER_PROMPT_FILE = PROMPTS_DIR / "user_prompt.txt"

OUTPUT_FILE = OUTPUT_DIR / "structured_anamneses.json"
FAILED_FILE = OUTPUT_DIR / "failed_anamneses.json"


# =========================
# УТИЛИТЫ
# =========================

def format_seconds(seconds: float) -> str:
    if seconds < 60:
        return f"{seconds:.2f} сек"

    minutes = int(seconds // 60)
    rest_seconds = seconds % 60

    return f"{minutes} мин {rest_seconds:.2f} сек"


def count_total_anamneses(patients: list[dict]) -> int:
    return sum(len(patient.get("anamneses", [])) for patient in patients)


# =========================
# ОБРАБОТКА ОДНОГО АНАМНЕЗА
# =========================

def process_one_anamnesis(
    config: dict,
    schema: dict,
    system_prompt: str,
    user_prompt_template: str,
    patient_guid: str,
    anamnesis_guid: str,
    date: str,
    anamnesis_text: str,
    index_label: str
) -> dict:
    user_prompt = render_user_prompt(
        user_prompt_template=user_prompt_template,
        anamnesis_text=anamnesis_text
    )

    print(f"{index_label} | Длина запроса: {len(user_prompt)} символов")

    raw_answer = send_to_model(
        config=config,
        system_prompt=system_prompt,
        user_prompt=user_prompt
    )

    model_json = extract_json_from_text(raw_answer)

    structured_json, error_fields = clean_and_validate_model_json(
        model_json=model_json,
        schema=schema
    )

    return {
        "patient_guid": patient_guid,
        "anamnesis_guid": anamnesis_guid,
        "date": date,
        "anamnesis_text": anamnesis_text,
        "structured_json": structured_json,
        "error_fields": error_fields,
        "needs_review": len(error_fields) > 0,
        "raw_model_answer": raw_answer
    }


# =========================
# MAIN
# =========================

def main():
    config = load_or_create_config(CONFIG_FILE)

    schema = load_schema(SCHEMA_FILE)
    patients = load_patients(INPUT_JSON_FILE)

    system_prompt = read_prompt_file(SYSTEM_PROMPT_FILE)
    user_prompt_template = read_prompt_file(USER_PROMPT_FILE)

    test_model(config)

    total_anamneses = count_total_anamneses(patients)

    print(f"Пациентов: {len(patients)}")
    print(f"Анамнезов: {total_anamneses}")

    output = {
        "patients": []
    }

    failed = []

    total_start_time = time.perf_counter()
    processed_count = 0

    for patient_index, patient in enumerate(patients, start=1):
        patient_guid = patient.get("patient_guid")
        anamneses = patient.get("anamneses", [])

        output_patient = {
            "patient_guid": patient_guid,
            "anamneses": []
        }

        output["patients"].append(output_patient)

        for anamnesis_index, anamnesis in enumerate(anamneses, start=1):
            processed_count += 1
            item_start_time = time.perf_counter()

            anamnesis_guid = anamnesis.get("anamnesis_guid")
            date = anamnesis.get("date")
            anamnesis_text = anamnesis.get("anamnesis_text", "")

            index_label = (
                f"[{processed_count}/{total_anamneses}] "
                f"Пациент {patient_index}, анамнез {anamnesis_index}"
            )

            print(f"\n{index_label} | Обработка...")

            try:
                result = process_one_anamnesis(
                    config=config,
                    schema=schema,
                    system_prompt=system_prompt,
                    user_prompt_template=user_prompt_template,
                    patient_guid=patient_guid,
                    anamnesis_guid=anamnesis_guid,
                    date=date,
                    anamnesis_text=anamnesis_text,
                    index_label=index_label
                )

                item_elapsed = time.perf_counter() - item_start_time
                result["processing_time_seconds"] = round(item_elapsed, 3)

                output_patient["anamneses"].append(result)

                save_json(output, OUTPUT_FILE)

                avg_time = (time.perf_counter() - total_start_time) / processed_count
                remaining = total_anamneses - processed_count
                eta = avg_time * remaining

                print(
                    f"{index_label} OK | "
                    f"время: {format_seconds(item_elapsed)} | "
                    f"ошибочные поля: {len(result['error_fields'])} | "
                    f"среднее: {format_seconds(avg_time)} | "
                    f"осталось примерно: {format_seconds(eta)}"
                )

                if result["error_fields"]:
                    print("Поля на проверку:", result["error_fields"])

            except requests.exceptions.RequestException as e:
                item_elapsed = time.perf_counter() - item_start_time

                error_text = str(e)

                print(f"{index_label} REQUEST ERROR:")
                print(error_text)

                failed.append({
                    "patient_guid": patient_guid,
                    "anamnesis_guid": anamnesis_guid,
                    "date": date,
                    "anamnesis_text": anamnesis_text,
                    "error": error_text,
                    "processing_time_seconds": round(item_elapsed, 3)
                })

                save_json(failed, FAILED_FILE)
            except ModelJsonParseError as e:
                item_elapsed = time.perf_counter() - item_start_time

                error_text = str(e)

                print(f"{index_label} JSON PARSE ERROR:")
                print(error_text)

                failed.append({
                    "patient_guid": patient_guid,
                    "anamnesis_guid": anamnesis_guid,
                    "date": date,
                    "anamnesis_text": anamnesis_text,
                    "error": error_text,
                    "raw_model_answer": e.raw_answer,
                    "processing_time_seconds": round(item_elapsed, 3)
                })

                save_json(failed, FAILED_FILE)
            except Exception as e:
                item_elapsed = time.perf_counter() - item_start_time

                error_text = str(e)

                print(f"{index_label} ERROR:")
                print(error_text)

                failed.append({
                    "patient_guid": patient_guid,
                    "anamnesis_guid": anamnesis_guid,
                    "date": date,
                    "anamnesis_text": anamnesis_text,
                    "error": error_text,
                    "processing_time_seconds": round(item_elapsed, 3)
                })

                save_json(failed, FAILED_FILE)

            time.sleep(config.get("sleep_between_requests", 1.0))

    total_elapsed = time.perf_counter() - total_start_time

    print("\nГотово.")
    print(f"Всего пациентов: {len(patients)}")
    print(f"Всего анамнезов: {total_anamneses}")
    print(f"Обработано: {processed_count}")
    print(f"Ошибок API/парсинга: {len(failed)}")
    print(f"Общее время: {format_seconds(total_elapsed)}")
    print(f"Результат: {OUTPUT_FILE}")
    print(f"Ошибки: {FAILED_FILE}")


if __name__ == "__main__":
    main()