import { useEffect, useMemo, useState } from "react";
import {
    approveAnamnesis,
    searchAnamneses,
    type AnamnesisFilter,
    type AnamnesisListItem,
} from "../api/anamnesisApi";
import { availableFields, availableFieldsMap } from "../constants/datasetFields";

type ViewMode = "all" | "invalid";

const PAGE_SIZE = 25;

const DEFAULT_FILTER: AnamnesisFilter = {
    page: 1,
    pageSize: PAGE_SIZE,
    checkpointMode: "ALL",
    onlyInvalid: false,
    fieldFilters: [],
};

export function AnamnesesPage() {
    const [filter, setFilter] = useState<AnamnesisFilter>(DEFAULT_FILTER);
    const [items, setItems] = useState<AnamnesisListItem[]>([]);
    const [totalCount, setTotalCount] = useState(0);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");
    const [approvingId, setApprovingId] = useState<number | null>(null);
    const [viewMode, setViewMode] = useState<ViewMode>("all");

    const visibleItems = useMemo(() => items, [items]);

    useEffect(() => {
        void loadData(DEFAULT_FILTER);
    }, []);

    async function loadData(override?: Partial<AnamnesisFilter>) {
        const nextFilter: AnamnesisFilter = {
            ...filter,
            ...override,
            onlyInvalid: viewMode === "invalid",
        };

        try {
            setLoading(true);
            setError("");
            const result = await searchAnamneses(nextFilter);
            setFilter(nextFilter);
            setItems(result.items);
            setTotalCount(result.totalCount);
        } catch (err) {
            console.error(err);
            setError("Не удалось загрузить анамнезы.");
        } finally {
            setLoading(false);
        }
    }

    async function handleApprove(id: number) {
        try {
            setApprovingId(id);
            setError("");
            await approveAnamnesis(id);
            await loadData();
        } catch (err) {
            console.error(err);
            setError(err instanceof Error ? err.message : "Не удалось одобрить анамнез.");
        } finally {
            setApprovingId(null);
        }
    }

    useEffect(() => {
        void loadData({ page: 1, onlyInvalid: viewMode === "invalid" });
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [viewMode]);

    return (
        <div className="page workspace-page">
            <div className="workspace-hero">
                <div>
                    <p className="workspace-kicker">Анамнезы</p>
                    <h1>Проверка корректности записей</h1>
                    <p className="workspace-subtitle">
                        Отдельный список анамнезов для просмотра всех записей или только тех,
                        которые попали на проверку из-за ошибочных колонок.
                    </p>
                </div>

                <div className="workspace-stats">
                    <div className="workspace-stat">
                        <span>Всего записей</span>
                        <strong>{totalCount}</strong>
                    </div>
                    <div className="workspace-stat">
                        <span>На странице</span>
                        <strong>{visibleItems.length}</strong>
                    </div>
                    <div className="workspace-stat">
                        <span>Требуют проверки</span>
                        <strong>{visibleItems.filter((item) => item.requiresReview).length}</strong>
                    </div>
                </div>
            </div>

            <section className="card workspace-block">
                <div className="workspace-block-header">
                    <div className="workspace-block-title-group">
                        <strong>Список анамнезов</strong>
                        <small>Подсветка показывает колонки, которые попали в список ошибочных.</small>
                    </div>

                    <div className="workspace-block-actions">
                        <div className="segmented-control">
                            <button
                                type="button"
                                className={viewMode === "all" ? "segment-active" : ""}
                                onClick={() => setViewMode("all")}
                            >
                                Все
                            </button>
                            <button
                                type="button"
                                className={viewMode === "invalid" ? "segment-active" : ""}
                                onClick={() => setViewMode("invalid")}
                            >
                                Только ошибочные
                            </button>
                        </div>

                        <input
                            className="table-search"
                            placeholder="Поиск по коду пациента, заболеванию, жалобам"
                            value={filter.searchText ?? ""}
                            onChange={(event) =>
                                setFilter((prev) => ({
                                    ...prev,
                                    searchText:
                                        event.target.value.trim() === ""
                                            ? undefined
                                            : event.target.value,
                                    page: 1,
                                }))
                            }
                        />

                        <button type="button" onClick={() => void loadData({ page: 1 })}>
                            Обновить
                        </button>
                    </div>
                </div>

                {error !== "" && <p className="error">{error}</p>}

                <div className="preview-table-shell">
                    {loading ? (
                        <div className="preview-table-empty">Загрузка...</div>
                    ) : (
                        <div className="preview-table-scroll">
                            <table className="preview-table review-table">
                                <thead>
                                    <tr>
                                        <th>Статус</th>
                                        <th>Действие</th>
                                        {availableFields.map((field) => (
                                            <th key={field.key}>{field.label}</th>
                                        ))}
                                    </tr>
                                </thead>
                                <tbody>
                                    {visibleItems.length === 0 ? (
                                        <tr>
                                            <td
                                                className="preview-table-empty-row"
                                                colSpan={availableFields.length + 2}
                                            >
                                                Подходящие анамнезы не найдены.
                                            </td>
                                        </tr>
                                    ) : (
                                        visibleItems.map((item) => (
                                            <tr key={item.id}>
                                                <td>
                                                    {item.requiresReview ? (
                                                        <span className="status-pill status-pill-warning">
                                                            На проверке
                                                        </span>
                                                    ) : item.reviewApproved ? (
                                                        <span className="status-pill status-pill-success">
                                                            Одобрен
                                                        </span>
                                                    ) : (
                                                        <span className="status-pill status-pill-muted">
                                                            Без ошибок
                                                        </span>
                                                    )}
                                                </td>
                                                <td>
                                                    <button
                                                        type="button"
                                                        className="secondary-button"
                                                        disabled={
                                                            !item.requiresReview ||
                                                            approvingId === item.id
                                                        }
                                                        onClick={() => void handleApprove(item.id)}
                                                    >
                                                        {approvingId === item.id
                                                            ? "Сохраняем..."
                                                            : "Одобрить"}
                                                    </button>
                                                </td>
                                                {availableFields.map((field) => (
                                                    <td
                                                        key={`${item.id}-${field.key}`}
                                                        className={
                                                            item.invalidColumns.includes(field.key)
                                                                ? "preview-cell-invalid"
                                                                : undefined
                                                        }
                                                    >
                                                        {formatCellValue(
                                                            item.values[field.key],
                                                            field.key
                                                        )}
                                                    </td>
                                                ))}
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
                        onClick={() => void loadData({ page: Math.max(1, filter.page - 1) })}
                    >
                        Назад
                    </button>

                    <span>
                        Страница {filter.page}, показано до {PAGE_SIZE} записей
                    </span>

                    <button
                        type="button"
                        disabled={filter.page * filter.pageSize >= totalCount}
                        onClick={() => void loadData({ page: filter.page + 1 })}
                    >
                        Вперед
                    </button>
                </div>
            </section>
        </div>
    );
}

function formatCellValue(value: unknown, fieldKey: string) {
    if (value === null || value === undefined || value === "") {
        return "-";
    }

    if (typeof value === "boolean") {
        return value ? "Да" : "Нет";
    }

    if (typeof value === "string") {
        const displayKind = availableFieldsMap[fieldKey]?.displayKind;

        if (displayKind === "medications") {
            return formatMedications(value);
        }

        if (displayKind === "json-array" || displayKind === "json-objects") {
            return formatJsonValue(value);
        }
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

        if (!Array.isArray(data)) {
            return value;
        }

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
    } catch {
        return value;
    }
}
