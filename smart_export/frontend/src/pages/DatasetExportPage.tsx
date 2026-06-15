import { useEffect, useMemo, useState, type ReactNode } from "react";
import {
    searchAnamneses,
    type AnamnesisFilter,
    type AnamnesisListItem,
    type FieldFilter,
} from "../api/anamnesisApi";
import { createDataset } from "../api/datasetApi";
import {
    availableFields,
    availableFieldsMap,
    fieldGroups,
    type ExportField,
    type ExportFieldGroup,
    type FieldDataType,
} from "../constants/datasetFields";

type DatasetExportPageProps = {
    onDatasetCreated: (datasetId: number) => void;
};

type CollapsibleBlockProps = {
    title: string;
    subtitle?: string;
    isOpen: boolean;
    onToggle: () => void;
    children: ReactNode;
    actions?: ReactNode;
};

type OperatorOption = {
    value: string;
    label: string;
};

type AdvancedFilterDraft = FieldFilter & {
    id: string;
};

const DEFAULT_PAGE_SIZE = 25;
const DEFAULT_FILTER: AnamnesisFilter = {
    page: 1,
    pageSize: DEFAULT_PAGE_SIZE,
    checkpointMode: "ALL",
    onlyInvalid: false,
    fieldFilters: [],
};

const DEFAULT_SELECTED_FIELDS = [
    "PatientCode",
    "AnamnesisDate",
    "Disease",
    "StElevationType",
    "QWaveType",
    "MyocardialInfarctionType",
    "Localization",
    "SeverityClass",
    "Medications",
];

const FIELD_WIDTHS: Record<string, number> = {
    Id: 100,
    PatientCode: 150,
    AnamnesisDate: 150,
    Disease: 190,
    StElevationType: 180,
    QWaveType: 150,
    MyocardialInfarctionType: 210,
    Localization: 210,
    SeverityClass: 220,
    CagPerformed: 150,
    CagResult: 240,
    CagResultDetailed: 320,
    CagDate: 150,
    Tbca: 140,
    InterventionDate: 180,
    Stenting: 240,
    StentType: 180,
    InstrumentalStudies: 300,
    ChestStudies: 300,
    FluorographyResult: 220,
    HypertensionDuration: 180,
    MaxBp: 220,
    ComfortableBp: 220,
    TargetBpValue: 180,
    TargetBp: 160,
    Medications: 340,
    PastDiseases: 280,
    Operations: 280,
    DiabetesStatus: 180,
    CovidVaccination: 180,
    StrokeHistory: 140,
    StrokeDate: 150,
    FamilyHistory: 260,
    RhythmDisorders: 220,
    ExerciseTolerance: 160,
    AnginaDynamics: 240,
    Complaints: 280,
    SmokingStatus: 140,
    HeightCm: 130,
    WeightKg: 130,
    Bmi: 130,
    Temperature: 140,
    Spo2: 120,
    TotalCholesterol: 150,
    Ldl: 130,
    Hdl: 130,
    Triglycerides: 130,
    Creatinine: 150,
    UricAcid: 160,
    Hba1c: 180,
    Glucose: 140,
    FreeComment: 320,
};

const STRING_OPERATORS: OperatorOption[] = [
    { value: "contains", label: "Содержит" },
    { value: "equals", label: "Равно" },
    { value: "notEquals", label: "Не равно" },
    { value: "isEmpty", label: "Пусто" },
    { value: "isNotEmpty", label: "Не пусто" },
];

const NUMBER_OPERATORS: OperatorOption[] = [
    { value: "equals", label: "Равно" },
    { value: "notEquals", label: "Не равно" },
    { value: "greaterOrEqual", label: "Больше или равно" },
    { value: "lessOrEqual", label: "Меньше или равно" },
    { value: "between", label: "Диапазон" },
    { value: "isEmpty", label: "Пусто" },
    { value: "isNotEmpty", label: "Не пусто" },
];

const DATE_OPERATORS: OperatorOption[] = [
    { value: "equals", label: "Дата равна" },
    { value: "notEquals", label: "Дата не равна" },
    { value: "greaterOrEqual", label: "С даты" },
    { value: "lessOrEqual", label: "По дату" },
    { value: "between", label: "Диапазон дат" },
    { value: "isEmpty", label: "Пусто" },
    { value: "isNotEmpty", label: "Не пусто" },
];

const BOOLEAN_OPERATORS: OperatorOption[] = [
    { value: "equals", label: "Равно" },
    { value: "notEquals", label: "Не равно" },
    { value: "isEmpty", label: "Пусто" },
    { value: "isNotEmpty", label: "Не пусто" },
];

export function DatasetExportPage({ onDatasetCreated }: DatasetExportPageProps) {
    const [items, setItems] = useState<AnamnesisListItem[]>([]);
    const [totalCount, setTotalCount] = useState(0);
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);
    const [savingDataset, setSavingDataset] = useState(false);
    const [datasetName, setDatasetName] = useState("");

    const [filtersOpen, setFiltersOpen] = useState(true);
    const [columnsOpen, setColumnsOpen] = useState(true);
    const [previewOpen, setPreviewOpen] = useState(true);
    const [advancedFiltersOpen, setAdvancedFiltersOpen] = useState(false);

    const [filter, setFilter] = useState<AnamnesisFilter>(DEFAULT_FILTER);
    const [selectedFields, setSelectedFields] = useState<string[]>(DEFAULT_SELECTED_FIELDS);
    const [advancedFilterDrafts, setAdvancedFilterDrafts] = useState<AdvancedFilterDraft[]>([]);

    const previewFields = useMemo(() => {
        return selectedFields
            .map((fieldKey) => availableFields.find((field) => field.key === fieldKey))
            .filter((field): field is ExportField => field !== undefined);
    }, [selectedFields]);

    const activeAdvancedFilters = useMemo(() => filter.fieldFilters ?? [], [filter.fieldFilters]);

    useEffect(() => {
        void loadData(DEFAULT_FILTER, true);
    }, []);

    async function loadData(
        override?: Partial<AnamnesisFilter>,
        replaceCurrentFilter = false
    ) {
        const nextFilter: AnamnesisFilter = {
            ...(replaceCurrentFilter ? DEFAULT_FILTER : filter),
            ...override,
            fieldFilters:
                override?.fieldFilters ??
                (replaceCurrentFilter ? [] : filter.fieldFilters ?? []),
            pageSize: DEFAULT_PAGE_SIZE,
        };

        try {
            setLoading(true);
            setError("");

            const result = await searchAnamneses(nextFilter);

            setFilter(nextFilter);
            setItems(result.items ?? []);
            setTotalCount(result.totalCount ?? 0);
        } catch (err) {
            console.error(err);
            setError("Не удалось загрузить список анамнезов.");
        } finally {
            setLoading(false);
        }
    }

    function updateTextFilter(name: keyof AnamnesisFilter, value: string) {
        setFilter((prev) => ({
            ...prev,
            [name]: value.trim() === "" ? undefined : value,
            page: 1,
        }));
    }

    function updateBooleanFilter(name: keyof AnamnesisFilter, value: string) {
        setFilter((prev) => ({
            ...prev,
            [name]: value === "" ? undefined : value === "true",
            page: 1,
        }));
    }

    function updateNumberFilter(name: keyof AnamnesisFilter, value: string) {
        setFilter((prev) => ({
            ...prev,
            [name]: value === "" ? undefined : Number(value),
            page: 1,
        }));
    }

    function toggleField(fieldKey: string) {
        setSelectedFields((prev) =>
            prev.includes(fieldKey)
                ? prev.filter((value) => value !== fieldKey)
                : [...prev, fieldKey]
        );
    }

    function selectAllFields() {
        setSelectedFields(availableFields.map((field) => field.key));
    }

    function clearSelectedFields() {
        setSelectedFields([]);
    }

    function selectGroupFields(group: ExportFieldGroup) {
        const groupKeys = group.fields.map((field) => field.key);

        setSelectedFields((prev) => Array.from(new Set([...prev, ...groupKeys])));
    }

    function clearGroupFields(group: ExportFieldGroup) {
        const groupKeys = new Set(group.fields.map((field) => field.key));
        setSelectedFields((prev) => prev.filter((field) => !groupKeys.has(field)));
    }

    function resetFilters() {
        setDatasetName("");
        setError("");
        setFilter(DEFAULT_FILTER);
        setAdvancedFilterDrafts([]);
        void loadData(DEFAULT_FILTER, true);
    }

    function validateSelectedFields() {
        if (selectedFields.length === 0) {
            setError("Выберите хотя бы одну колонку для датасета.");
            return false;
        }

        return true;
    }

    async function handleCreateDataset() {
        try {
            setError("");

            if (!validateSelectedFields()) {
                return;
            }

            setSavingDataset(true);

            const createdDataset = await createDataset({
                ...filter,
                name: datasetName.trim() === "" ? undefined : datasetName.trim(),
                fields: selectedFields,
                fieldFilters: activeAdvancedFilters,
            });

            onDatasetCreated(createdDataset.id);
        } catch (err) {
            console.error(err);
            setError(err instanceof Error ? err.message : "Ошибка сохранения датасета.");
        } finally {
            setSavingDataset(false);
        }
    }

    function openAdvancedFilters() {
        setAdvancedFilterDrafts(
            activeAdvancedFilters.length > 0
                ? activeAdvancedFilters.map((filterItem) => ({
                      ...filterItem,
                      id: buildDraftId(),
                  }))
                : [createEmptyAdvancedFilterDraft()]
        );
        setAdvancedFiltersOpen(true);
    }

    function addAdvancedFilterRow() {
        setAdvancedFilterDrafts((prev) => [...prev, createEmptyAdvancedFilterDraft()]);
    }

    function removeAdvancedFilterRow(id: string) {
        setAdvancedFilterDrafts((prev) => prev.filter((item) => item.id !== id));
    }

    function updateAdvancedFilterRow(id: string, patch: Partial<AdvancedFilterDraft>) {
        setAdvancedFilterDrafts((prev) =>
            prev.map((item) => {
                if (item.id !== id) {
                    return item;
                }

                const next = { ...item, ...patch };

                if (patch.fieldKey) {
                    next.operator = getDefaultOperator(
                        availableFieldsMap[patch.fieldKey]?.dataType ?? "string"
                    );
                    next.value = "";
                    next.valueTo = "";
                }

                if (patch.operator) {
                    next.value = "";
                    next.valueTo = "";
                }

                return next;
            })
        );
    }

    function applyAdvancedFilters() {
        const normalized = normalizeAdvancedFilters(advancedFilterDrafts);
        setFilter((prev) => ({
            ...prev,
            fieldFilters: normalized,
            page: 1,
        }));
        setAdvancedFiltersOpen(false);
        void loadData({ fieldFilters: normalized, page: 1 });
    }

    function clearAdvancedFilters() {
        setAdvancedFilterDrafts([createEmptyAdvancedFilterDraft()]);
    }

    return (
        <div className="page workspace-page">
            <div className="workspace-hero">
                <div>
                    <p className="workspace-kicker">Формирование датасета</p>
                    <h1>Подготовка исследовательской выборки</h1>
                    <p className="workspace-subtitle">
                        Настройте отбор анамнезов, добавьте контрольные точки, выберите
                        колонки по схеме и проверьте предпросмотр будущего датасета.
                    </p>
                </div>

                <div className="workspace-stats">
                    <div className="workspace-stat">
                        <span>Колонки</span>
                        <strong>{previewFields.length}</strong>
                    </div>
                    <div className="workspace-stat">
                        <span>Записей найдено</span>
                        <strong>{totalCount}</strong>
                    </div>
                    <div className="workspace-stat">
                        <span>Превью</span>
                        <strong>до {DEFAULT_PAGE_SIZE}</strong>
                    </div>
                </div>
            </div>

            <div className="workspace-stack">
                <CollapsibleBlock
                    title="Блок фильтрации"
                    subtitle="Быстрые фильтры, контрольные точки и расширенные условия отбора."
                    isOpen={filtersOpen}
                    onToggle={() => setFiltersOpen((prev) => !prev)}
                    actions={
                        <div className="buttons">
                            <button
                                type="button"
                                className="secondary-button"
                                onClick={openAdvancedFilters}
                            >
                                Расширенные фильтры
                                {activeAdvancedFilters.length > 0
                                    ? ` (${activeAdvancedFilters.length})`
                                    : ""}
                            </button>
                            <button
                                type="button"
                                className="secondary-button"
                                onClick={resetFilters}
                            >
                                Сбросить
                            </button>
                            <button type="button" onClick={() => void loadData({ page: 1 })}>
                                Применить
                            </button>
                        </div>
                    }
                >
                    <div className="filters">
                        <FieldControl label="Свободный поиск">
                            <input
                                placeholder="Заболевание, жалобы, комментарий, код пациента"
                                value={filter.searchText ?? ""}
                                onChange={(e) => updateTextFilter("searchText", e.target.value)}
                            />
                        </FieldControl>

                        <FieldControl label="Заболевание">
                            <input
                                placeholder="Например, инфаркт миокарда"
                                value={filter.disease ?? ""}
                                onChange={(e) => updateTextFilter("disease", e.target.value)}
                            />
                        </FieldControl>

                        <FieldControl label="Тип подъема ST">
                            <input
                                placeholder="Например, с подъемом ST"
                                value={filter.stElevationType ?? ""}
                                onChange={(e) =>
                                    updateTextFilter("stElevationType", e.target.value)
                                }
                            />
                        </FieldControl>

                        <FieldControl label="Зубец Q">
                            <input
                                placeholder="Например, с зубцом Q"
                                value={filter.qWaveType ?? ""}
                                onChange={(e) => updateTextFilter("qWaveType", e.target.value)}
                            />
                        </FieldControl>

                        <FieldControl label="Тип инфаркта миокарда">
                            <input
                                value={filter.myocardialInfarctionType ?? ""}
                                onChange={(e) =>
                                    updateTextFilter("myocardialInfarctionType", e.target.value)
                                }
                            />
                        </FieldControl>

                        <FieldControl label="Локализация">
                            <input
                                value={filter.localization ?? ""}
                                onChange={(e) => updateTextFilter("localization", e.target.value)}
                            />
                        </FieldControl>

                        <FieldControl label="Класс тяжести">
                            <input
                                value={filter.severityClass ?? ""}
                                onChange={(e) => updateTextFilter("severityClass", e.target.value)}
                            />
                        </FieldControl>

                        <FieldControl label="КАГ выполнена">
                            <select
                                value={
                                    filter.cagPerformed === undefined
                                        ? ""
                                        : filter.cagPerformed
                                          ? "true"
                                          : "false"
                                }
                                onChange={(e) => updateBooleanFilter("cagPerformed", e.target.value)}
                            >
                                <option value="">Любое значение</option>
                                <option value="true">Да</option>
                                <option value="false">Нет</option>
                            </select>
                        </FieldControl>

                        <FieldControl label="Дата анамнеза с">
                            <input
                                type="date"
                                value={filter.dateFrom ?? ""}
                                onChange={(e) => updateTextFilter("dateFrom", e.target.value)}
                            />
                        </FieldControl>

                        <FieldControl label="Дата анамнеза по">
                            <input
                                type="date"
                                value={filter.dateTo ?? ""}
                                onChange={(e) => updateTextFilter("dateTo", e.target.value)}
                            />
                        </FieldControl>

                        <FieldControl label="Только ошибочные">
                            <select
                                value={filter.onlyInvalid ? "true" : "false"}
                                onChange={(e) =>
                                    setFilter((prev) => ({
                                        ...prev,
                                        onlyInvalid: e.target.value === "true",
                                        page: 1,
                                    }))
                                }
                            >
                                <option value="false">Все анамнезы</option>
                                <option value="true">Только на проверку</option>
                            </select>
                        </FieldControl>
                    </div>

                    <div className="checkpoint-panel">
                        <div className="section-header">
                            <div>
                                <h3>Контрольные точки</h3>
                                <p className="muted">
                                    Отбор первой и последней записи, регулярных точек, последнего
                                    анамнеза или всей динамики по периоду.
                                </p>
                            </div>
                        </div>

                        <div className="filters checkpoint-grid">
                            <FieldControl label="Режим">
                                <select
                                    value={filter.checkpointMode ?? "ALL"}
                                    onChange={(e) =>
                                        setFilter((prev) => ({
                                            ...prev,
                                            checkpointMode: e.target.value as AnamnesisFilter["checkpointMode"],
                                            page: 1,
                                        }))
                                    }
                                >
                                    <option value="ALL">ALL</option>
                                    <option value="FIRST_LAST">FIRST_LAST</option>
                                    <option value="REGULAR">REGULAR</option>
                                    <option value="LATEST">LATEST</option>
                                </select>
                            </FieldControl>

                            <FieldControl label="Минимальный интервал, дней">
                                <input
                                    type="number"
                                    min="0"
                                    value={filter.minIntervalDays ?? ""}
                                    onChange={(e) =>
                                        updateNumberFilter("minIntervalDays", e.target.value)
                                    }
                                />
                            </FieldControl>

                            <FieldControl label="Шаг периода, мес.">
                                <input
                                    type="number"
                                    min="1"
                                    value={filter.periodMonths ?? ""}
                                    onChange={(e) =>
                                        updateNumberFilter("periodMonths", e.target.value)
                                    }
                                />
                            </FieldControl>

                            <FieldControl label="Окно допуска, дней">
                                <input
                                    type="number"
                                    min="0"
                                    value={filter.toleranceDays ?? ""}
                                    onChange={(e) =>
                                        updateNumberFilter("toleranceDays", e.target.value)
                                    }
                                />
                            </FieldControl>

                            <FieldControl label="Допустимо пропусков">
                                <input
                                    type="number"
                                    min="0"
                                    value={filter.allowedMissingPoints ?? ""}
                                    onChange={(e) =>
                                        updateNumberFilter(
                                            "allowedMissingPoints",
                                            e.target.value
                                        )
                                    }
                                />
                            </FieldControl>
                        </div>
                    </div>

                    {activeAdvancedFilters.length > 0 ? (
                        <div className="advanced-filter-summary">
                            {activeAdvancedFilters.map((activeFilter, index) => (
                                <span className="detail-tag" key={`${activeFilter.fieldKey}-${index}`}>
                                    {describeFieldFilter(activeFilter)}
                                </span>
                            ))}
                        </div>
                    ) : null}
                </CollapsibleBlock>

                <CollapsibleBlock
                    title="Блок выбора колонок"
                    subtitle="Выбранные поля сразу появляются в предпросмотре будущего датасета."
                    isOpen={columnsOpen}
                    onToggle={() => setColumnsOpen((prev) => !prev)}
                    actions={
                        <div className="buttons">
                            <button type="button" className="secondary-button" onClick={clearSelectedFields}>
                                Очистить
                            </button>
                            <button type="button" onClick={selectAllFields}>
                                Выбрать все
                            </button>
                        </div>
                    }
                >
                    <div className="field-groups-grid">
                        {fieldGroups.map((group) => {
                            const selectedCount = group.fields.filter((field) =>
                                selectedFields.includes(field.key)
                            ).length;

                            return (
                                <section className="field-group-card" key={group.title}>
                                    <div className="field-group-card-header">
                                        <div>
                                            <h3>{group.title}</h3>
                                            <p className="muted">
                                                Выбрано {selectedCount} из {group.fields.length}
                                            </p>
                                        </div>
                                        <div className="buttons">
                                            <button
                                                type="button"
                                                className="secondary-button"
                                                onClick={() => clearGroupFields(group)}
                                            >
                                                Очистить
                                            </button>
                                            <button
                                                type="button"
                                                onClick={() => selectGroupFields(group)}
                                            >
                                                Выбрать
                                            </button>
                                        </div>
                                    </div>

                                    <div className="field-grid">
                                        {group.fields.map((field) => (
                                            <label className="field-checkbox" key={field.key}>
                                                <input
                                                    type="checkbox"
                                                    checked={selectedFields.includes(field.key)}
                                                    onChange={() => toggleField(field.key)}
                                                />
                                                <span>{field.label}</span>
                                            </label>
                                        ))}
                                    </div>
                                </section>
                            );
                        })}
                    </div>
                </CollapsibleBlock>

                <CollapsibleBlock
                    title="Блок списка анамнезов"
                    subtitle="Предпросмотр будущего датасета с выбранными колонками. Показываем до 25 строк."
                    isOpen={previewOpen}
                    onToggle={() => setPreviewOpen((prev) => !prev)}
                    actions={
                        <div className="preview-actions">
                            <input
                                className="preview-dataset-name"
                                placeholder="Название датасета"
                                value={datasetName}
                                onChange={(e) => setDatasetName(e.target.value)}
                            />
                            <button
                                type="button"
                                onClick={handleCreateDataset}
                                disabled={savingDataset}
                            >
                                {savingDataset ? "Сохраняем..." : "Сохранить датасет"}
                            </button>
                        </div>
                    }
                >
                    {error !== "" && <p className="error">{error}</p>}

                    <div className="preview-summary">
                        <div>
                            Найдено записей: <strong>{totalCount}</strong>
                        </div>
                        <div>
                            Колонок в превью: <strong>{previewFields.length}</strong>
                        </div>
                        <div>
                            Ошибочных в текущем окне:{" "}
                            <strong>{items.filter((item) => item.requiresReview).length}</strong>
                        </div>
                    </div>

                    <div className="queue-note">
                        После сохранения откроется карточка датасета. В ней можно следить за
                        генерацией и отдельно запускать экспорт.
                    </div>

                    <div className="preview-table-shell">
                        {loading ? (
                            <div className="preview-table-empty">Загрузка...</div>
                        ) : previewFields.length === 0 ? (
                            <div className="preview-table-empty">
                                Выберите хотя бы одну колонку, чтобы увидеть предпросмотр.
                            </div>
                        ) : (
                            <div className="preview-table-scroll">
                                <table className="preview-table">
                                    <colgroup>
                                        {previewFields.map((field) => (
                                            <col
                                                key={field.key}
                                                style={{ width: FIELD_WIDTHS[field.key] ?? 190 }}
                                            />
                                        ))}
                                    </colgroup>
                                    <thead>
                                        <tr>
                                            {previewFields.map((field) => (
                                                <th key={field.key}>{field.label}</th>
                                            ))}
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {items.length === 0 ? (
                                            <tr>
                                                <td
                                                    className="preview-table-empty-row"
                                                    colSpan={previewFields.length}
                                                >
                                                    По выбранным фильтрам записи не найдены.
                                                </td>
                                            </tr>
                                        ) : (
                                            items.map((item) => (
                                                <tr key={item.id}>
                                                    {previewFields.map((field) => {
                                                        const isInvalid = item.invalidColumns.includes(
                                                            field.key
                                                        );

                                                        return (
                                                            <td
                                                                key={`${item.id}-${field.key}`}
                                                                className={
                                                                    isInvalid
                                                                        ? "preview-cell-invalid"
                                                                        : undefined
                                                                }
                                                            >
                                                                {formatPreviewValue(
                                                                    item.values[field.key],
                                                                    field
                                                                )}
                                                            </td>
                                                        );
                                                    })}
                                                </tr>
                                            ))
                                        )}
                                    </tbody>
                                </table>
                            </div>
                        )}
                    </div>

                    <div className="pagination">
                        <button
                            type="button"
                            className="secondary-button"
                            disabled={filter.page <= 1}
                            onClick={() =>
                                void loadData({ page: Math.max(1, filter.page - 1) })
                            }
                        >
                            Назад
                        </button>

                        <span>
                            Страница {filter.page}, показано до {DEFAULT_PAGE_SIZE} записей
                        </span>

                        <button
                            type="button"
                            disabled={filter.page * filter.pageSize >= totalCount}
                            onClick={() => void loadData({ page: filter.page + 1 })}
                        >
                            Вперед
                        </button>
                    </div>
                </CollapsibleBlock>
            </div>

            {advancedFiltersOpen ? (
                <AdvancedFiltersModal
                    drafts={advancedFilterDrafts}
                    onClose={() => setAdvancedFiltersOpen(false)}
                    onAdd={addAdvancedFilterRow}
                    onRemove={removeAdvancedFilterRow}
                    onChange={updateAdvancedFilterRow}
                    onApply={applyAdvancedFilters}
                    onClear={clearAdvancedFilters}
                />
            ) : null}
        </div>
    );
}

function AdvancedFiltersModal({
    drafts,
    onClose,
    onAdd,
    onRemove,
    onChange,
    onApply,
    onClear,
}: {
    drafts: AdvancedFilterDraft[];
    onClose: () => void;
    onAdd: () => void;
    onRemove: (id: string) => void;
    onChange: (id: string, patch: Partial<AdvancedFilterDraft>) => void;
    onApply: () => void;
    onClear: () => void;
}) {
    return (
        <div
            className="modal-backdrop"
            onClick={(event) => {
                if (event.target === event.currentTarget) {
                    onClose();
                }
            }}
        >
            <div className="filter-modal">
                <div className="filter-modal-header">
                    <div>
                        <h2>Расширенные фильтры</h2>
                        <p className="muted">
                            Добавьте любое поле схемы и задайте значение, диапазон или условие
                            пустоты.
                        </p>
                    </div>

                    <button type="button" className="secondary-button" onClick={onClose}>
                        Закрыть
                    </button>
                </div>

                <div className="filter-modal-actions">
                    <button type="button" onClick={onAdd}>
                        Добавить фильтр
                    </button>
                    <button type="button" className="secondary-button" onClick={onClear}>
                        Очистить список
                    </button>
                </div>

                <div className="dynamic-filters">
                    {drafts.map((draft) => {
                        const field = availableFieldsMap[draft.fieldKey] ?? availableFields[0];
                        const operators = getOperators(field.dataType);

                        return (
                            <div className="dynamic-filter-row" key={draft.id}>
                                <select
                                    value={draft.fieldKey}
                                    onChange={(event) =>
                                        onChange(draft.id, { fieldKey: event.target.value })
                                    }
                                >
                                    {availableFields.map((item) => (
                                        <option key={item.key} value={item.key}>
                                            {item.label}
                                        </option>
                                    ))}
                                </select>

                                <select
                                    value={draft.operator}
                                    onChange={(event) =>
                                        onChange(draft.id, { operator: event.target.value })
                                    }
                                >
                                    {operators.map((operator) => (
                                        <option key={operator.value} value={operator.value}>
                                            {operator.label}
                                        </option>
                                    ))}
                                </select>

                                {renderFilterValueInputs(draft, field, onChange)}

                                <button
                                    type="button"
                                    className="danger-button"
                                    onClick={() => onRemove(draft.id)}
                                >
                                    Удалить
                                </button>
                            </div>
                        );
                    })}
                </div>

                <div className="filter-modal-footer">
                    <button type="button" className="secondary-button" onClick={onClose}>
                        Отмена
                    </button>
                    <button type="button" onClick={onApply}>
                        Применить фильтры
                    </button>
                </div>
            </div>
        </div>
    );
}

function renderFilterValueInputs(
    draft: AdvancedFilterDraft,
    field: ExportField,
    onChange: (id: string, patch: Partial<AdvancedFilterDraft>) => void
) {
    if (draft.operator === "isEmpty" || draft.operator === "isNotEmpty") {
        return (
            <>
                <div className="muted">Значение не требуется</div>
                <div />
            </>
        );
    }

    if (field.dataType === "boolean") {
        return (
            <>
                <select
                    value={draft.value ?? ""}
                    onChange={(event) => onChange(draft.id, { value: event.target.value })}
                >
                    <option value="">Выберите</option>
                    <option value="true">Да</option>
                    <option value="false">Нет</option>
                </select>
                <div />
            </>
        );
    }

    const inputType =
        field.dataType === "date"
            ? "date"
            : field.dataType === "number"
              ? "number"
              : "text";

    if (draft.operator === "between") {
        return (
            <>
                <input
                    type={inputType}
                    step={field.dataType === "number" ? "any" : undefined}
                    placeholder="От"
                    value={draft.value ?? ""}
                    onChange={(event) => onChange(draft.id, { value: event.target.value })}
                />
                <input
                    type={inputType}
                    step={field.dataType === "number" ? "any" : undefined}
                    placeholder="До"
                    value={draft.valueTo ?? ""}
                    onChange={(event) => onChange(draft.id, { valueTo: event.target.value })}
                />
            </>
        );
    }

    return (
        <>
            <input
                type={inputType}
                step={field.dataType === "number" ? "any" : undefined}
                placeholder="Значение"
                value={draft.value ?? ""}
                onChange={(event) => onChange(draft.id, { value: event.target.value })}
            />
            <div />
        </>
    );
}

function CollapsibleBlock({
    title,
    subtitle,
    isOpen,
    onToggle,
    actions,
    children,
}: CollapsibleBlockProps) {
    return (
        <section className="card workspace-block">
            <div className="workspace-block-header">
                <button type="button" className="workspace-block-toggle" onClick={onToggle}>
                    <span className="workspace-block-toggle-icon">{isOpen ? "-" : "+"}</span>
                    <span className="workspace-block-title-group">
                        <strong>{title}</strong>
                        {subtitle ? <small>{subtitle}</small> : null}
                    </span>
                </button>

                {actions ? <div className="workspace-block-actions">{actions}</div> : null}
            </div>

            {isOpen ? <div className="workspace-block-body">{children}</div> : null}
        </section>
    );
}

function FieldControl({
    label,
    children,
    className,
}: {
    label: string;
    children: ReactNode;
    className?: string;
}) {
    return (
        <label className={`field-control${className ? ` ${className}` : ""}`}>
            <span>{label}</span>
            {children}
        </label>
    );
}

function formatPreviewValue(value: unknown, field: ExportField) {
    if (value === null || value === undefined || value === "") {
        return "-";
    }

    if (typeof value === "boolean") {
        return value ? "Да" : "Нет";
    }

    if (typeof value === "number") {
        return String(value);
    }

    if (typeof value === "string") {
        if (field.displayKind === "medications") {
            return formatMedications(value);
        }

        if (field.displayKind === "json-array" || field.displayKind === "json-objects") {
            return formatJsonValue(value);
        }

        if (/^\d{4}-\d{2}-\d{2}/.test(value)) {
            return formatDateString(value);
        }

        return value;
    }

    return String(value);
}

function formatMedications(value: string) {
    try {
        const data = JSON.parse(value) as Array<{
            название?: string;
            дозировка_мг?: number;
            кратность_приема_в_день?: number;
            количество_таблеток_в_день?: number;
        }>;

        if (!Array.isArray(data) || data.length === 0) {
            return "-";
        }

        return data
            .map((item) => {
                const parts = [item.название].filter(Boolean);

                if (item.дозировка_мг !== undefined) {
                    parts.push(`${item.дозировка_мг} мг`);
                }

                if (item.кратность_приема_в_день !== undefined) {
                    parts.push(`${item.кратность_приема_в_день} р/д`);
                }

                if (item.количество_таблеток_в_день !== undefined) {
                    parts.push(`${item.количество_таблеток_в_день} таб/д`);
                }

                return parts.join(", ");
            })
            .join("; ");
    } catch {
        return value;
    }
}

function formatJsonValue(value: string) {
    try {
        const data = JSON.parse(value);

        if (Array.isArray(data)) {
            return data
                .map((item) => {
                    if (typeof item === "string") {
                        return item;
                    }

                    if (item && typeof item === "object") {
                        return Object.values(item)
                            .filter((part) => part !== null && part !== undefined && part !== "")
                            .join(", ");
                    }

                    return String(item);
                })
                .join("; ");
        }

        return value;
    } catch {
        return value;
    }
}

function formatDateString(value: string) {
    const match = value.match(/^(\d{4})-(\d{2})-(\d{2})/);

    if (!match) {
        return value;
    }

    return `${match[3]}.${match[2]}.${match[1]}`;
}

function getOperators(dataType: FieldDataType) {
    switch (dataType) {
        case "number":
            return NUMBER_OPERATORS;
        case "date":
            return DATE_OPERATORS;
        case "boolean":
            return BOOLEAN_OPERATORS;
        default:
            return STRING_OPERATORS;
    }
}

function getDefaultOperator(dataType: FieldDataType) {
    return dataType === "string" ? "contains" : "equals";
}

function createEmptyAdvancedFilterDraft(): AdvancedFilterDraft {
    return {
        id: buildDraftId(),
        fieldKey: availableFields[0]?.key ?? "Disease",
        operator: getDefaultOperator(availableFields[0]?.dataType ?? "string"),
        value: "",
        valueTo: "",
    };
}

function buildDraftId() {
    return `${Date.now()}-${Math.random().toString(16).slice(2)}`;
}

function normalizeAdvancedFilters(drafts: AdvancedFilterDraft[]): FieldFilter[] {
    return drafts.flatMap((draft) => {
        const field = availableFieldsMap[draft.fieldKey];

        if (!field) {
            return [];
        }

        const operator = draft.operator || getDefaultOperator(field.dataType);
        const value = (draft.value ?? "").trim();
        const valueTo = (draft.valueTo ?? "").trim();
        const baseFilter: FieldFilter = {
            fieldKey: field.key,
            operator,
        };

        if (operator === "isEmpty" || operator === "isNotEmpty") {
            return [baseFilter];
        }

        if (operator === "between") {
            return value !== "" && valueTo !== ""
                ? [{ ...baseFilter, value, valueTo }]
                : [];
        }

        return value !== "" ? [{ ...baseFilter, value }] : [];
    });
}

function describeFieldFilter(filter: FieldFilter) {
    const field = availableFieldsMap[filter.fieldKey];
    const fieldLabel = field?.label ?? filter.fieldKey;
    const operatorLabel = getOperators(field?.dataType ?? "string").find(
        (item) => item.value === filter.operator
    )?.label;

    if (filter.operator === "isEmpty" || filter.operator === "isNotEmpty") {
        return `${fieldLabel}: ${operatorLabel ?? filter.operator}`;
    }

    if (filter.operator === "between") {
        return `${fieldLabel}: ${filter.value ?? "-"} .. ${filter.valueTo ?? "-"}`;
    }

    if (field?.dataType === "boolean") {
        return `${fieldLabel}: ${operatorLabel ?? filter.operator} ${
            filter.value === "true" ? "Да" : "Нет"
        }`;
    }

    return `${fieldLabel}: ${operatorLabel ?? filter.operator} ${filter.value ?? ""}`.trim();
}
