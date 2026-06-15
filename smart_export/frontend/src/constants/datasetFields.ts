export type FieldDataType = "string" | "number" | "date" | "boolean";

export type FieldDisplayKind =
    | "text"
    | "medications"
    | "json-array"
    | "json-objects";

export type ExportField = {
    key: string;
    label: string;
    dataType: FieldDataType;
    displayKind?: FieldDisplayKind;
};

export type ExportFieldGroup = {
    title: string;
    fields: ExportField[];
};

export const fieldGroups: ExportFieldGroup[] = [
    {
        title: "Системные поля",
        fields: [
            { key: "Id", label: "ID", dataType: "number" },
            { key: "PatientCode", label: "Код пациента", dataType: "string" },
            { key: "AnamnesisDate", label: "Дата анамнеза", dataType: "date" },
        ],
    },
    {
        title: "Основные данные",
        fields: [
            { key: "Disease", label: "Заболевание", dataType: "string" },
            { key: "StElevationType", label: "Тип подъема ST", dataType: "string" },
            { key: "QWaveType", label: "Зубец Q", dataType: "string" },
            { key: "MyocardialInfarctionType", label: "Тип инфаркта миокарда", dataType: "string" },
            { key: "Localization", label: "Локализация", dataType: "string" },
            { key: "SeverityClass", label: "Класс тяжести", dataType: "string" },
        ],
    },
    {
        title: "КАГ и вмешательства",
        fields: [
            { key: "CagPerformed", label: "КАГ выполнена", dataType: "boolean" },
            { key: "CagResult", label: "Результат КАГ", dataType: "string" },
            { key: "CagResultDetailed", label: "Результат КАГ детализированный", dataType: "string" },
            { key: "CagDate", label: "Дата КАГ", dataType: "date" },
            { key: "Tbca", label: "ТБКА", dataType: "string" },
            { key: "InterventionDate", label: "Дата ТБКА / стентирования", dataType: "date" },
            { key: "Stenting", label: "Стентирование", dataType: "string" },
            { key: "StentType", label: "Тип стента", dataType: "string" },
        ],
    },
    {
        title: "Исследования",
        fields: [
            {
                key: "InstrumentalStudies",
                label: "Инструментальные исследования с результатом",
                dataType: "string",
                displayKind: "json-objects",
            },
            {
                key: "ChestStudies",
                label: "Исследования органов грудной клетки",
                dataType: "string",
                displayKind: "json-objects",
            },
            { key: "FluorographyResult", label: "Флюорография", dataType: "string" },
        ],
    },
    {
        title: "Артериальное давление",
        fields: [
            { key: "HypertensionDuration", label: "Длительность АГ", dataType: "string" },
            { key: "MaxBp", label: "Максимальное повышение уровня АД", dataType: "string" },
            { key: "ComfortableBp", label: "Удовлетворительное самочувствие при АД", dataType: "string" },
            { key: "TargetBpValue", label: "Значение целевого АД", dataType: "string" },
            { key: "TargetBp", label: "Целевое АД", dataType: "string" },
        ],
    },
    {
        title: "Терапия и анамнез",
        fields: [
            {
                key: "Medications",
                label: "Лекарственные препараты",
                dataType: "string",
                displayKind: "medications",
            },
            {
                key: "PastDiseases",
                label: "Перенесенные заболевания",
                dataType: "string",
                displayKind: "json-array",
            },
            {
                key: "Operations",
                label: "Операции",
                dataType: "string",
                displayKind: "json-array",
            },
            { key: "DiabetesStatus", label: "Сахарный диабет", dataType: "string" },
            { key: "CovidVaccination", label: "Вакцинация от COVID-19", dataType: "string" },
            { key: "StrokeHistory", label: "ОНМК", dataType: "string" },
            { key: "StrokeDate", label: "Дата ОНМК", dataType: "date" },
            {
                key: "FamilyHistory",
                label: "Наследственный анамнез",
                dataType: "string",
                displayKind: "json-array",
            },
        ],
    },
    {
        title: "Жалобы и симптомы",
        fields: [
            { key: "RhythmDisorders", label: "Нарушения ритма сердца", dataType: "string" },
            { key: "ExerciseTolerance", label: "ТФН", dataType: "string" },
            { key: "AnginaDynamics", label: "Ангинозные боли в динамике", dataType: "string" },
            {
                key: "Complaints",
                label: "Жалобы",
                dataType: "string",
                displayKind: "json-array",
            },
            { key: "SmokingStatus", label: "Курение", dataType: "string" },
        ],
    },
    {
        title: "Физикальные и лабораторные данные",
        fields: [
            { key: "HeightCm", label: "Рост, см", dataType: "number" },
            { key: "WeightKg", label: "Вес, кг", dataType: "number" },
            { key: "Bmi", label: "ИМТ", dataType: "number" },
            { key: "Temperature", label: "Температура", dataType: "number" },
            { key: "Spo2", label: "SpO2", dataType: "number" },
            { key: "TotalCholesterol", label: "ОХС", dataType: "number" },
            { key: "Ldl", label: "ЛПНП", dataType: "number" },
            { key: "Hdl", label: "ЛПВП", dataType: "number" },
            { key: "Triglycerides", label: "ТГ", dataType: "number" },
            { key: "Creatinine", label: "Креатинин", dataType: "number" },
            { key: "UricAcid", label: "Мочевая кислота", dataType: "number" },
            { key: "Hba1c", label: "Гликированный гемоглобин", dataType: "number" },
            { key: "Glucose", label: "Глюкоза", dataType: "number" },
        ],
    },
    {
        title: "Комментарий",
        fields: [{ key: "FreeComment", label: "Свободный клинический комментарий", dataType: "string" }],
    },
];

export const availableFields = fieldGroups.flatMap((group) => group.fields);

export const availableFieldsMap = Object.fromEntries(
    availableFields.map((field) => [field.key, field])
) as Record<string, ExportField>;
