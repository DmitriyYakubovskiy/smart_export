import json
import csv
import re
from pathlib import Path
from typing import Any


# =========================
# ФАЙЛЫ
# =========================

BASE_DIR = Path(__file__).resolve().parent

INPUT_DIR = BASE_DIR / "input"
OUTPUT_DIR = BASE_DIR / "output"
REPORT_DIR = BASE_DIR / "reports"

REPORT_DIR.mkdir(exist_ok=True)

SCHEMA_FILE = INPUT_DIR / "schema_table_iter_3_clean.json"

# Эталонная разметка
GOLD_FILE = INPUT_DIR / "anamnez_correct_schema_3_cleaned.json"

# Результат модели
PRED_FILE = OUTPUT_DIR / "structured_anamneses.json"

METRICS_JSON_FILE = REPORT_DIR / "metrics_report.json"
FIELD_METRICS_CSV_FILE = REPORT_DIR / "field_metrics.csv"
MISMATCHES_JSON_FILE = REPORT_DIR / "mismatches.json"


# =========================
# ЗАГРУЗКА
# =========================

def load_json(path: str | Path) -> Any:
    with open(path, "r", encoding="utf-8") as f:
        return json.load(f)


def save_json(data: Any, path: str | Path):
    Path(path).write_text(
        json.dumps(data, ensure_ascii=False, indent=2),
        encoding="utf-8"
    )


# =========================
# СХЕМА
# =========================

def get_schema_fields(schema: dict) -> list[str]:
    return [col["name"] for col in schema["columns"]]


# =========================
# НОРМАЛИЗАЦИЯ
# =========================

def normalize_med_name(name):
    if name is None:
        return None

    name = str(name).lower().strip()
    name = name.replace("ё", "е")
    name = re.sub(r"\s+", " ", name)

    aliases = {
        "омерпазол": "омепразол",
        "ацетилсалициловая к-та": "аск",
        "ацетилсалициловая кислота": "аск",
        "кардиомагнил": "аск",
        "тромбитал": "аск",
        "брилинта": "тикагрелор",
        "перидоприл": "периндоприл",
        "перинева": "периндоприл",
        "зокардис": "зофеноприл",
        "конкор": "бисопролол",
        "верошпирон": "спиронолактон",
        "кардура": "доксазозин",
        "доксазозон": "доксазозин",
    }

    return aliases.get(name, name)


def normalize_med_number(value):
    if value is None:
        return None

    if isinstance(value, bool):
        return value

    if isinstance(value, (int, float)):
        value = float(value)
        if value.is_integer():
            return int(value)
        return round(value, 6)

    if isinstance(value, str):
        value = value.replace(",", ".").strip()
        value = re.sub(r"[^\d.\-]", "", value)

        if not value:
            return None

        try:
            num = float(value)
            if num.is_integer():
                return int(num)
            return round(num, 6)
        except ValueError:
            return None

    return value


def normalize_med_obj(med):
    if not isinstance(med, dict):
        return None

    name = normalize_med_name(med.get("название"))

    if not name:
        return None

    return {
        "название": name,
        "дозировка_мг": normalize_med_number(med.get("дозировка_мг")),
        "кратность_приема_в_день": normalize_med_number(med.get("кратность_приема_в_день")),
        "количество_таблеток_в_день": normalize_med_number(med.get("количество_таблеток_в_день")),
    }


def meds_to_dict(meds):
    """
    Превращает массив препаратов в словарь:
    название -> объект препарата

    Если препарат с одним названием встретился несколько раз,
    оставляем первый вариант.
    """
    result = {}

    if not isinstance(meds, list):
        return result

    for med in meds:
        normalized = normalize_med_obj(med)

        if normalized is None:
            continue

        name = normalized["название"]

        if name not in result:
            result[name] = normalized

    return result


def compare_one_med(gold_med, pred_med):
    """
    Считает score одного препарата.

    Если препарат найден по названию:
    - название считается совпавшим;
    - дальше отдельно проверяются дозировка, кратность, количество таблеток.

    score = среднее по 4 полям.
    """
    fields = [
        "название",
        "дозировка_мг",
        "кратность_приема_в_день",
        "количество_таблеток_в_день",
    ]

    matches = {}
    correct_count = 0

    for field in fields:
        gold_value = gold_med.get(field)
        pred_value = pred_med.get(field)

        is_match = gold_value == pred_value
        matches[field] = {
            "gold": gold_value,
            "pred": pred_value,
            "match": is_match
        }

        if is_match:
            correct_count += 1

    score = correct_count / len(fields)

    return score, matches


def compare_medications(gold_meds, pred_meds):
    gold = meds_to_dict(gold_meds)
    pred = meds_to_dict(pred_meds)

    gold_names = set(gold.keys())
    pred_names = set(pred.keys())

    matched_names = gold_names & pred_names
    missed_names = gold_names - pred_names
    extra_names = pred_names - gold_names

    per_med = []

    # Считаем score по каждому препарату из эталона
    for name in sorted(gold_names):
        gold_med = gold[name]

        if name not in pred:
            per_med.append({
                "препарат": name,
                "found": False,
                "score": 0.0,
                "matches": {
                    "название": {
                        "gold": name,
                        "pred": None,
                        "match": False
                    },
                    "дозировка_мг": {
                        "gold": gold_med.get("дозировка_мг"),
                        "pred": None,
                        "match": False
                    },
                    "кратность_приема_в_день": {
                        "gold": gold_med.get("кратность_приема_в_день"),
                        "pred": None,
                        "match": False
                    },
                    "количество_таблеток_в_день": {
                        "gold": gold_med.get("количество_таблеток_в_день"),
                        "pred": None,
                        "match": False
                    }
                }
            })
            continue

        pred_med = pred[name]

        score, matches = compare_one_med(gold_med, pred_med)

        per_med.append({
            "препарат": name,
            "found": True,
            "score": round(score, 6),
            "matches": matches
        })

    medication_accuracy = (
        round(sum(item["score"] for item in per_med) / len(per_med), 6)
        if per_med else None
    )

    name_precision = (
        round(len(matched_names) / len(pred_names), 6)
        if pred_names else None
    )

    name_recall = (
        round(len(matched_names) / len(gold_names), 6)
        if gold_names else None
    )

    name_f1 = f1_score(name_precision, name_recall)

    return {
        "medication_accuracy": medication_accuracy,

        "name_precision": name_precision,
        "name_recall": name_recall,
        "name_f1": name_f1,

        "gold_count": len(gold_names),
        "pred_count": len(pred_names),
        "matched_count": len(matched_names),

        "matched_names": sorted(matched_names),
        "missed_names": sorted(missed_names),
        "extra_names": sorted(extra_names),

        "per_med": per_med
    }

def evaluate_medications_field(
    gold_rows: dict[str, dict],
    pred_rows: dict[str, dict],
) -> tuple[dict, list[dict]]:
    field_name = "Лекарственные препараты"

    total = 0
    scores = []

    total_gold_meds = 0
    total_pred_meds = 0
    total_matched_meds = 0

    mismatches = []

    for anamnesis_id, gold_row in gold_rows.items():
        pred_row = pred_rows.get(anamnesis_id)

        gold_meds = gold_row.get(field_name, [])
        pred_meds = pred_row.get(field_name, []) if pred_row else []

        result = compare_medications(gold_meds, pred_meds)

        total += 1

        # Если лекарств нет ни в эталоне, ни в предсказании — это правильное совпадение поля
        if result["medication_accuracy"] is None:
            row_score = 1.0 if result["gold_count"] == 0 and result["pred_count"] == 0 else 0.0
        else:
            row_score = result["medication_accuracy"]

        scores.append(row_score)

        total_gold_meds += result["gold_count"]
        total_pred_meds += result["pred_count"]
        total_matched_meds += result["matched_count"]

        if row_score != 1.0 or result["extra_names"]:
            mismatches.append({
                "anamnesis_id": anamnesis_id,
                "field": field_name,
                "reason": "medications_mismatch",
                "medication_accuracy": result["medication_accuracy"],
                "row_score": row_score,
                "name_precision": result["name_precision"],
                "name_recall": result["name_recall"],
                "missed_names": result["missed_names"],
                "extra_names": result["extra_names"],
                "per_med": result["per_med"]
            })

    correct_score_sum = round(sum(scores), 6) if scores else 0

    accuracy = (
        round(correct_score_sum / total, 6)
        if total else None
    )

    precision = (
        round(total_matched_meds / total_pred_meds, 6)
        if total_pred_meds else None
    )

    recall = (
        round(total_matched_meds / total_gold_meds, 6)
        if total_gold_meds else None
    )

    f1 = f1_score(precision, recall)

    metrics = {
        "field": field_name,
        "total": total,
        "correct": correct_score_sum,
        "accuracy": accuracy,

        "support_gold": total_gold_meds,
        "support_pred": total_pred_meds,

        "correct_present": total_matched_meds,
        "precision": precision,
        "recall": recall,
        "f1": f1,

        "false_positive": max(total_pred_meds - total_matched_meds, 0),
        "false_negative": max(total_gold_meds - total_matched_meds, 0),

        "mismatches": len(mismatches),
        "metric_type": "array_of_medications"
    }

    return metrics, mismatches
def normalize_string(value: str) -> str:
    value = value.strip()
    value = value.replace("…", "...")
    value = value.replace("–", "-")
    value = value.replace("—", "-")
    value = re.sub(r"\s+", " ", value)
    return value


def normalize_value(value: Any) -> Any:
    """
    Нормализация нужна, чтобы мелкие различия не ломали сравнение:
    - лишние пробелы;
    - запятая/точка в числах;
    - многоточие … и ...
    - порядок ключей в объектах.
    """
    if value is None:
        return None

    if isinstance(value, str):
        value = normalize_string(value)

        # Если строка похожа на число, нормализуем десятичную запятую
        number_like = value.replace(",", ".")
        if re.fullmatch(r"-?\d+(\.\d+)?", number_like):
            try:
                num = float(number_like)
                if num.is_integer():
                    return int(num)
                return num
            except ValueError:
                pass

        return value

    if isinstance(value, bool):
        return value

    if isinstance(value, int):
        return value

    if isinstance(value, float):
        return round(value, 6)

    if isinstance(value, list):
        normalized_items = [normalize_value(item) for item in value]

        # Для массивов объектов порядок обычно не важен
        try:
            return sorted(
                normalized_items,
                key=lambda x: json.dumps(x, ensure_ascii=False, sort_keys=True)
            )
        except TypeError:
            return normalized_items

    if isinstance(value, dict):
        return {
            key: normalize_value(value[key])
            for key in sorted(value.keys())
        }

    return value


def is_present(value: Any) -> bool:
    """
    present = поле реально заполнено.
    Важно:
    false считается заполненным значением.
    0 считается заполненным значением.
    null и [] считаются отсутствием значения.
    """
    if value is None:
        return False

    if value == []:
        return False

    return True


def values_equal(gold_value: Any, pred_value: Any) -> bool:
    return normalize_value(gold_value) == normalize_value(pred_value)


# =========================
# ПРИВЕДЕНИЕ ФОРМАТОВ
# =========================

def flatten_gold_rows(gold_data: Any) -> dict[str, dict]:
    """
    Ожидаемый gold формат:

    [
      {
        "anamnesis_id": "...",
        "anamnesis_text": "...",
        "Тип подъема ST": false,
        ...
      }
    ]

    Также поддерживает:
    [
      {
        "anamnesis_guid": "...",
        ...
      }
    ]
    """
    rows = {}

    if not isinstance(gold_data, list):
        raise ValueError("GOLD_FILE должен быть массивом объектов")

    for item in gold_data:
        anamnesis_id = (
            item.get("anamnesis_id")
            or item.get("anamnesis_guid")
            or item.get("id")
        )

        if not anamnesis_id:
            raise ValueError(f"В эталоне нет anamnesis_id/anamnesis_guid: {item}")

        rows[str(anamnesis_id)] = item

    return rows


def flatten_pred_rows(pred_data: Any) -> dict[str, dict]:
    """
    Поддерживает формат результата:

    {
      "patients": [
        {
          "patient_guid": "...",
          "anamneses": [
            {
              "anamnesis_guid": "...",
              "structured_json": {...}
            }
          ]
        }
      ]
    }

    Также поддерживает плоский список.
    """
    rows = {}

    # Вариант {"patients": [...]}
    if isinstance(pred_data, dict) and "patients" in pred_data:
        for patient in pred_data["patients"]:
            for anamnesis in patient.get("anamneses", []):
                anamnesis_id = (
                    anamnesis.get("anamnesis_guid")
                    or anamnesis.get("anamnesis_id")
                    or anamnesis.get("id")
                )

                if not anamnesis_id:
                    continue

                row = {}

                row["patient_guid"] = anamnesis.get("patient_guid") or patient.get("patient_guid")
                row["anamnesis_id"] = anamnesis_id
                row["date"] = anamnesis.get("date")
                row["anamnesis_text"] = anamnesis.get("anamnesis_text")

                structured_json = anamnesis.get("structured_json", {})
                if isinstance(structured_json, dict):
                    row.update(structured_json)

                row["error_fields"] = anamnesis.get("error_fields", [])
                row["needs_review"] = anamnesis.get("needs_review", False)

                rows[str(anamnesis_id)] = row

        return rows

    # Вариант плоского списка
    if isinstance(pred_data, list):
        for item in pred_data:
            anamnesis_id = (
                item.get("anamnesis_id")
                or item.get("anamnesis_guid")
                or item.get("id")
            )

            if not anamnesis_id:
                continue

            if "structured_json" in item and isinstance(item["structured_json"], dict):
                row = dict(item)
                row.update(item["structured_json"])
            else:
                row = item

            rows[str(anamnesis_id)] = row

        return rows

    raise ValueError("PRED_FILE должен быть {'patients': [...]} или массивом объектов")


# =========================
# МЕТРИКИ
# =========================

def safe_div(num: int | float, den: int | float) -> float | None:
    if den == 0:
        return None
    return round(num / den, 6)


def f1_score(precision: float | None, recall: float | None) -> float | None:
    if precision is None or recall is None:
        return None

    if precision + recall == 0:
        return 0.0

    return round(2 * precision * recall / (precision + recall), 6)


def evaluate_field(
    field_name: str,
    gold_rows: dict[str, dict],
    pred_rows: dict[str, dict],
) -> tuple[dict, list[dict]]:
    total = 0
    correct = 0

    gold_present_count = 0
    pred_present_count = 0
    correct_present_count = 0

    false_positive = 0
    false_negative = 0

    mismatches = []

    for anamnesis_id, gold_row in gold_rows.items():
        pred_row = pred_rows.get(anamnesis_id)

        if pred_row is None:
            total += 1
            gold_value = gold_row.get(field_name)
            pred_value = None

            if is_present(gold_value):
                gold_present_count += 1
                false_negative += 1

            mismatches.append({
                "anamnesis_id": anamnesis_id,
                "field": field_name,
                "reason": "prediction_missing",
                "gold": gold_value,
                "pred": None
            })

            continue

        gold_value = gold_row.get(field_name)
        pred_value = pred_row.get(field_name)

        total += 1

        gold_present = is_present(gold_value)
        pred_present = is_present(pred_value)

        if gold_present:
            gold_present_count += 1

        if pred_present:
            pred_present_count += 1

        exact_match = values_equal(gold_value, pred_value)

        if exact_match:
            correct += 1

            if gold_present and pred_present:
                correct_present_count += 1
        else:
            if pred_present:
                false_positive += 1

            if gold_present:
                false_negative += 1

            mismatches.append({
                "anamnesis_id": anamnesis_id,
                "field": field_name,
                "reason": "value_mismatch",
                "gold": gold_value,
                "pred": pred_value
            })

    accuracy = safe_div(correct, total)
    precision = safe_div(correct_present_count, pred_present_count)
    recall = safe_div(correct_present_count, gold_present_count)
    f1 = f1_score(precision, recall)

    metrics = {
        "field": field_name,
        "total": total,
        "correct": correct,
        "accuracy": accuracy,

        "support_gold": gold_present_count,
        "support_pred": pred_present_count,

        "correct_present": correct_present_count,
        "precision": precision,
        "recall": recall,
        "f1": f1,

        "false_positive": false_positive,
        "false_negative": false_negative,
        "mismatches": len(mismatches)
    }

    return metrics, mismatches


def evaluate_all_fields(
    schema_fields: list[str],
    gold_rows: dict[str, dict],
    pred_rows: dict[str, dict],
) -> dict:
    field_metrics = []
    all_mismatches = []

    for field_name in schema_fields:
        if field_name == "Лекарственные препараты":
            metrics, mismatches = evaluate_medications_field(
                gold_rows=gold_rows,
                pred_rows=pred_rows
            )
        else:
            metrics, mismatches = evaluate_field(
                field_name=field_name,
                gold_rows=gold_rows,
                pred_rows=pred_rows
            )

        field_metrics.append(metrics)
        all_mismatches.extend(mismatches)

    macro_accuracy_values = [
        item["accuracy"]
        for item in field_metrics
        if item["accuracy"] is not None
    ]

    macro_precision_values = [
        item["precision"]
        for item in field_metrics
        if item["precision"] is not None
    ]

    macro_recall_values = [
        item["recall"]
        for item in field_metrics
        if item["recall"] is not None
    ]

    macro_f1_values = [
        item["f1"]
        for item in field_metrics
        if item["f1"] is not None
    ]

    total_cells = sum(item["total"] for item in field_metrics)
    total_correct = sum(item["correct"] for item in field_metrics)

    total_gold_present = sum(item["support_gold"] for item in field_metrics)
    total_pred_present = sum(item["support_pred"] for item in field_metrics)
    total_correct_present = sum(item["correct_present"] for item in field_metrics)

    micro_accuracy = safe_div(total_correct, total_cells)
    micro_precision = safe_div(total_correct_present, total_pred_present)
    micro_recall = safe_div(total_correct_present, total_gold_present)
    micro_f1 = f1_score(micro_precision, micro_recall)

    summary = {
        "gold_rows": len(gold_rows),
        "pred_rows": len(pred_rows),
        "fields_count": len(schema_fields),

        "micro": {
            "accuracy": micro_accuracy,
            "precision": micro_precision,
            "recall": micro_recall,
            "f1": micro_f1
        },

        "macro": {
            "accuracy": round(sum(macro_accuracy_values) / len(macro_accuracy_values), 6)
            if macro_accuracy_values else None,

            "precision": round(sum(macro_precision_values) / len(macro_precision_values), 6)
            if macro_precision_values else None,

            "recall": round(sum(macro_recall_values) / len(macro_recall_values), 6)
            if macro_recall_values else None,

            "f1": round(sum(macro_f1_values) / len(macro_f1_values), 6)
            if macro_f1_values else None
        }
    }

    return {
        "summary": summary,
        "field_metrics": field_metrics,
        "mismatches": all_mismatches
    }


# =========================
# СОХРАНЕНИЕ CSV
# =========================

def save_field_metrics_csv(field_metrics: list[dict], path: str | Path):
    if not field_metrics:
        return

    columns = [
        "field",
        "total",
        "correct",
        "accuracy",
        "support_gold",
        "support_pred",
        "correct_present",
        "precision",
        "recall",
        "f1",
        "false_positive",
        "false_negative",
        "mismatches"
    ]

    with open(path, "w", encoding="utf-8-sig", newline="") as f:
        writer = csv.DictWriter(f, fieldnames=columns, delimiter=";")
        writer.writeheader()

        for row in field_metrics:
            writer.writerow({
                key: row.get(key)
                for key in columns
            })


# =========================
# MAIN
# =========================

def main():
    schema = load_json(SCHEMA_FILE)
    gold_data = load_json(GOLD_FILE)
    pred_data = load_json(PRED_FILE)

    schema_fields = get_schema_fields(schema)

    gold_rows = flatten_gold_rows(gold_data)
    pred_rows = flatten_pred_rows(pred_data)

    report = evaluate_all_fields(
        schema_fields=schema_fields,
        gold_rows=gold_rows,
        pred_rows=pred_rows
    )

    save_json(report, METRICS_JSON_FILE)
    save_json(report["mismatches"], MISMATCHES_JSON_FILE)
    save_field_metrics_csv(report["field_metrics"], FIELD_METRICS_CSV_FILE)

    print("Готово.")
    print(f"Эталонных анамнезов: {report['summary']['gold_rows']}")
    print(f"Предсказанных анамнезов: {report['summary']['pred_rows']}")
    print(f"Полей: {report['summary']['fields_count']}")

    print("\nMicro average:")
    print(json.dumps(report["summary"]["micro"], ensure_ascii=False, indent=2))

    print("\nMacro average:")
    print(json.dumps(report["summary"]["macro"], ensure_ascii=False, indent=2))

    print(f"\nОтчет JSON: {METRICS_JSON_FILE}")
    print(f"Метрики по полям CSV: {FIELD_METRICS_CSV_FILE}")
    print(f"Ошибки сравнения: {MISMATCHES_JSON_FILE}")


if __name__ == "__main__":
    main()