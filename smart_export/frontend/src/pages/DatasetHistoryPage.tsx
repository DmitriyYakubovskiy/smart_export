import { useEffect, useMemo, useState } from "react";
import {
    createDatasetExport,
    downloadDatasetExport,
    getDatasetDetails,
    getDatasetHistory,
    getDatasetPreview,
    type DatasetAppliedFilter,
    type DatasetColumn,
    type DatasetDetails,
    type DatasetExportJob,
    type DatasetHistoryItem,
    type DatasetPreview,
} from "../api/datasetApi";
import { availableFields } from "../constants/datasetFields";

type DatasetHistoryPageProps = {
    selectedDatasetId: number | null;
    onSelectDataset: (datasetId: number | null) => void;
};

const EXPORT_FORMATS = [
    { key: "csv", label: "CSV", description: "Готовый исходный CSV без повторной генерации." },
    { key: "excel", label: "Excel", description: "Excel-файл на основе уже сохраненного CSV." },
    { key: "spss", label: "SPSS CSV", description: "CSV для дальнейшей загрузки в SPSS." },
] as const;

const displayKindByLabel = new Map(
    availableFields.map((field) => [field.label, field.displayKind ?? "text"] as const)
);

type InfoModalState =
    | { type: "filters"; title: string; filters: DatasetAppliedFilter[] }
    | { type: "columns"; title: string; columns: DatasetColumn[] }
    | null;

export function DatasetHistoryPage({
    selectedDatasetId,
    onSelectDataset,
}: DatasetHistoryPageProps) {
    const [datasets, setDatasets] = useState<DatasetHistoryItem[]>([]);
    const [selectedDataset, setSelectedDataset] = useState<DatasetDetails | null>(null);
    const [loading, setLoading] = useState(true);
    const [detailsLoading, setDetailsLoading] = useState(false);
    const [error, setError] = useState("");
    const [exportActionKey, setExportActionKey] = useState("");
    const [infoModalState, setInfoModalState] = useState<InfoModalState>(null);
    const [previewOpen, setPreviewOpen] = useState(false);
    const [previewLoading, setPreviewLoading] = useState(false);
    const [datasetPreview, setDatasetPreview] = useState<DatasetPreview | null>(null);

    const needsPolling = useMemo(() => {
        const historyPending = datasets.some((dataset) => isActiveStatus(dataset.generationStatus));
        const detailGenerationPending =
            selectedDataset !== null && isActiveStatus(selectedDataset.generationStatus);
        const exportPending =
            selectedDataset?.exportJobs.some((job) => isActiveStatus(job.status)) ?? false;

        return historyPending || detailGenerationPending || exportPending;
    }, [datasets, selectedDataset]);

    useEffect(() => {
        void loadHistory();
    }, []);

    useEffect(() => {
        if (selectedDatasetId === null) {
            setSelectedDataset(null);
            return;
        }

        void loadDetails(selectedDatasetId);
    }, [selectedDatasetId]);

    useEffect(() => {
        if (!needsPolling) {
            return;
        }

        const timer = window.setInterval(() => {
            void loadHistory(false);

            if (selectedDatasetId !== null) {
                void loadDetails(selectedDatasetId, false);
            }
        }, 2000);

        return () => window.clearInterval(timer);
    }, [needsPolling, selectedDatasetId]);

    async function loadHistory(showLoader = true) {
        try {
            if (showLoader) {
                setLoading(true);
            }

            setError("");
            const result = await getDatasetHistory();
            setDatasets(result);

            if (selectedDatasetId === null && result.length > 0) {
                onSelectDataset(result[0].id);
            }
        } catch (err) {
            console.error(err);
            setError("Не удалось загрузить историю датасетов.");
        } finally {
            if (showLoader) {
                setLoading(false);
            }
        }
    }

    async function loadDetails(datasetId: number, showLoader = true) {
        try {
            if (showLoader) {
                setDetailsLoading(true);
            }

            setError("");
            const result = await getDatasetDetails(datasetId);
            setSelectedDataset(result);
        } catch (err) {
            console.error(err);
            setError("Не удалось загрузить детали датасета.");
        } finally {
            if (showLoader) {
                setDetailsLoading(false);
            }
        }
    }

    async function handleExport(datasetId: number, format: "excel" | "csv" | "spss") {
        try {
            setError("");
            setExportActionKey(`${datasetId}-${format}`);

            const selectedJob = selectedDataset?.exportJobs.find(
                (job) => job.format.toLowerCase() === normalizeFormat(format)
            );

            if (selectedJob && selectedJob.status === "Completed") {
                await downloadDatasetExport(datasetId, selectedJob);
                return;
            }

            await createDatasetExport(datasetId, format);
            await Promise.all([loadHistory(false), loadDetails(datasetId, false)]);
        } catch (err) {
            console.error(err);
            setError(err instanceof Error ? err.message : "Не удалось выполнить экспорт датасета.");
        } finally {
            setExportActionKey("");
        }
    }

    async function openPreview() {
        if (!selectedDataset) {
            return;
        }

        try {
            setError("");
            setPreviewLoading(true);
            setPreviewOpen(true);
            const preview = await getDatasetPreview(selectedDataset.id, 25);
            setDatasetPreview(preview);
        } catch (err) {
            console.error(err);
            setPreviewOpen(false);
            setError(err instanceof Error ? err.message : "Не удалось загрузить предпросмотр датасета.");
        } finally {
            setPreviewLoading(false);
        }
    }

    function closePreview() {
        setPreviewOpen(false);
        setDatasetPreview(null);
    }

    return (
        <div className="page dataset-history-page">
            <div className="workspace-hero">
                <div>
                    <p className="workspace-kicker">История датасетов</p>
                    <h1>Сохраненные наборы и экспорт</h1>
                    <p className="workspace-subtitle">
                        Здесь можно смотреть готовность датасета, параметры отбора, состав колонок
                        и сам сохраненный набор строк.
                    </p>
                </div>

                <div className="workspace-stats">
                    <div className="workspace-stat">
                        <span>Всего датасетов</span>
                        <strong>{datasets.length}</strong>
                    </div>
                    <div className="workspace-stat">
                        <span>В генерации</span>
                        <strong>
                            {datasets.filter((dataset) => isActiveStatus(dataset.generationStatus)).length}
                        </strong>
                    </div>
                    <div className="workspace-stat">
                        <span>Активные очереди</span>
                        <strong>{needsPolling ? "есть" : "нет"}</strong>
                    </div>
                </div>
            </div>

            {error !== "" && <p className="error">{error}</p>}

            <div className="dataset-history-layout">
                <section className="card dataset-history-sidebar">
                    <div className="section-header">
                        <div>
                            <h2>Сохраненные датасеты</h2>
                            <p className="muted">История формирования, генерации и экспорта.</p>
                        </div>

                        <button type="button" className="secondary-button" onClick={() => void loadHistory()}>
                            Обновить
                        </button>
                    </div>

                    {loading ? (
                        <p>Загрузка...</p>
                    ) : datasets.length === 0 ? (
                        <p className="muted">Пока нет сохраненных датасетов.</p>
                    ) : (
                        <div className="history-list">
                            {datasets.map((dataset) => (
                                <button
                                    key={dataset.id}
                                    type="button"
                                    className={
                                        selectedDatasetId === dataset.id
                                            ? "history-item history-item-active"
                                            : "history-item"
                                    }
                                    onClick={() => onSelectDataset(dataset.id)}
                                >
                                    <div className="history-item-main">
                                        <div>
                                            <h3>{dataset.name}</h3>
                                            <p className="muted">Создан: {formatDate(dataset.createdAtUtc)}</p>
                                            <p className="muted">
                                                Автор: {dataset.createdByEmail ?? "Неизвестно"}
                                            </p>
                                        </div>

                                        <div className="history-badges">
                                            <span className="history-badge">Поля: {dataset.fieldCount}</span>
                                            <span className="history-badge">Записи: {dataset.itemCount}</span>
                                        </div>
                                    </div>

                                    <StatusPill status={dataset.generationStatus} />
                                    <ProgressBar progress={dataset.generationProgress} />

                                    <p className="history-progress-text">
                                        {dataset.generationMessage ?? "Нет сообщения"}
                                    </p>
                                </button>
                            ))}
                        </div>
                    )}
                </section>

                <section className="card dataset-history-content">
                    <div className="section-header">
                        <div>
                            <h2>Карточка датасета</h2>
                            <p className="muted">
                                Подробности по генерации, экспорту, фильтрам, колонкам и
                                предпросмотру содержимого.
                            </p>
                        </div>

                        {selectedDatasetId !== null ? (
                            <button
                                type="button"
                                className="secondary-button"
                                onClick={() => void loadDetails(selectedDatasetId)}
                            >
                                Обновить детали
                            </button>
                        ) : null}
                    </div>

                    {detailsLoading ? (
                        <p>Загрузка деталей...</p>
                    ) : selectedDataset === null ? (
                        <p className="muted">
                            Выберите датасет из списка слева, чтобы увидеть его статус и содержимое.
                        </p>
                    ) : (
                        <div className="dataset-details">
                            <div className="dataset-details-header">
                                <div>
                                    <h3>{selectedDataset.name}</h3>
                                    <p className="muted">Создан: {formatDate(selectedDataset.createdAtUtc)}</p>
                                    <p className="muted">
                                        Автор: {selectedDataset.createdByEmail ?? "Неизвестно"}
                                    </p>
                                </div>

                                <div className="history-badges">
                                    <span className="history-badge">Записи: {selectedDataset.itemCount}</span>
                                    <span className="history-badge">Колонки: {selectedDataset.columns.length}</span>
                                    <span className="history-badge">Фильтры: {selectedDataset.appliedFilters.length}</span>
                                </div>
                            </div>

                            <div className="details-block">
                                <div className="details-block-header">
                                    <div>
                                        <h3>Параметры датасета</h3>
                                        <p className="muted">
                                            Быстрый обзор по отбору записей, составу колонок и
                                            самому сохраненному набору.
                                        </p>
                                    </div>
                                </div>

                                <div className="detail-grid">
                                    <div className="detail-cell">
                                        <span>Применено фильтров</span>
                                        <strong>{selectedDataset.appliedFilters.length}</strong>
                                    </div>
                                    <div className="detail-cell">
                                        <span>Выбрано колонок</span>
                                        <strong>{selectedDataset.columns.length}</strong>
                                    </div>
                                    <div className="detail-cell">
                                        <span>ID анамнезов</span>
                                        <strong>{selectedDataset.anamnesisIds.length}</strong>
                                    </div>
                                </div>

                                <div className="details-actions-row">
                                    <button
                                        type="button"
                                        className="secondary-button"
                                        onClick={openPreview}
                                        disabled={!selectedDataset.sourceCsvAvailable}
                                    >
                                        Смотреть датасет
                                    </button>
                                    <button
                                        type="button"
                                        className="secondary-button"
                                        onClick={() =>
                                            setInfoModalState({
                                                type: "filters",
                                                title: `Фильтры датасета "${selectedDataset.name}"`,
                                                filters: selectedDataset.appliedFilters,
                                            })
                                        }
                                    >
                                        Смотреть фильтры
                                    </button>
                                    <button
                                        type="button"
                                        className="secondary-button"
                                        onClick={() =>
                                            setInfoModalState({
                                                type: "columns",
                                                title: `Колонки датасета "${selectedDataset.name}"`,
                                                columns: selectedDataset.columns,
                                            })
                                        }
                                    >
                                        Смотреть колонки
                                    </button>
                                </div>
                            </div>

                            <div className="details-block">
                                <div className="details-block-header">
                                    <div>
                                        <h3>Генерация датасета</h3>
                                        <p className="muted">
                                            Исходный CSV сохраняется один раз и потом используется для
                                            предпросмотра и экспорта.
                                        </p>
                                    </div>
                                    <StatusPill status={selectedDataset.generationStatus} />
                                </div>

                                <ProgressBar progress={selectedDataset.generationProgress} />
                                <p className="history-progress-text">
                                    {selectedDataset.generationMessage ?? "Нет сообщения"}
                                </p>

                                <div className="detail-grid">
                                    <div className="detail-cell">
                                        <span>Начало генерации</span>
                                        <strong>
                                            {selectedDataset.generationStartedAtUtc
                                                ? formatDate(selectedDataset.generationStartedAtUtc)
                                                : "-"}
                                        </strong>
                                    </div>
                                    <div className="detail-cell">
                                        <span>Завершение генерации</span>
                                        <strong>
                                            {selectedDataset.generationCompletedAtUtc
                                                ? formatDate(selectedDataset.generationCompletedAtUtc)
                                                : "-"}
                                        </strong>
                                    </div>
                                    <div className="detail-cell">
                                        <span>Исходный CSV</span>
                                        <strong>
                                            {selectedDataset.sourceCsvAvailable
                                                ? formatBytes(selectedDataset.sourceCsvSizeBytes)
                                                : "Пока не готов"}
                                        </strong>
                                    </div>
                                </div>
                            </div>

                            <div className="details-block">
                                <h3>Экспорт</h3>
                                <div className="export-grid">
                                    {EXPORT_FORMATS.map((formatItem) => {
                                        const job = findLatestJob(selectedDataset.exportJobs, formatItem.key);
                                        const actionKey = `${selectedDataset.id}-${formatItem.key}`;
                                        const isBusy = exportActionKey === actionKey;
                                        const canDownload = job?.status === "Completed";
                                        const isRunning = job ? isActiveStatus(job.status) : false;

                                        return (
                                            <div className="export-card" key={formatItem.key}>
                                                <div className="export-card-header">
                                                    <div>
                                                        <h4>{formatItem.label}</h4>
                                                        <p className="muted">{formatItem.description}</p>
                                                    </div>
                                                    <StatusPill status={job?.status ?? "NotStarted"} />
                                                </div>

                                                <ProgressBar progress={job?.progress ?? 0} />
                                                <p className="history-progress-text">
                                                    {job?.message ?? "Экспорт еще не запускался."}
                                                </p>

                                                <div className="detail-grid">
                                                    <div className="detail-cell">
                                                        <span>Последний запрос</span>
                                                        <strong>{job ? formatDate(job.requestedAtUtc) : "-"}</strong>
                                                    </div>
                                                    <div className="detail-cell">
                                                        <span>Готовый файл</span>
                                                        <strong>{job?.fileName ?? "Еще не создан"}</strong>
                                                    </div>
                                                    <div className="detail-cell">
                                                        <span>Размер</span>
                                                        <strong>{formatBytes(job?.fileSizeBytes)}</strong>
                                                    </div>
                                                </div>

                                                <button
                                                    type="button"
                                                    className={canDownload ? "" : "secondary-button"}
                                                    disabled={
                                                        isBusy ||
                                                        selectedDataset.generationStatus !== "Completed" ||
                                                        isRunning
                                                    }
                                                    onClick={() =>
                                                        void handleExport(selectedDataset.id, formatItem.key)
                                                    }
                                                >
                                                    {isBusy
                                                        ? "Подождите..."
                                                        : canDownload
                                                          ? "Скачать"
                                                          : "Подготовить"}
                                                </button>
                                            </div>
                                        );
                                    })}
                                </div>
                            </div>

                            <div className="details-block">
                                <h3>ID анамнезов</h3>
                                <div className="details-tags">
                                    {selectedDataset.anamnesisIds.length === 0 ? (
                                        <span className="detail-tag detail-tag-id">
                                            Появятся после генерации
                                        </span>
                                    ) : (
                                        selectedDataset.anamnesisIds.map((id) => (
                                            <span className="detail-tag detail-tag-id" key={id}>
                                                {id}
                                            </span>
                                        ))
                                    )}
                                </div>
                            </div>
                        </div>
                    )}
                </section>
            </div>

            {infoModalState ? (
                <DatasetInfoModal
                    modalState={infoModalState}
                    onClose={() => setInfoModalState(null)}
                />
            ) : null}

            {previewOpen ? (
                <DatasetPreviewModal
                    datasetName={selectedDataset?.name ?? "Датасет"}
                    loading={previewLoading}
                    preview={datasetPreview}
                    onClose={closePreview}
                />
            ) : null}
        </div>
    );
}

function DatasetInfoModal({
    modalState,
    onClose,
}: {
    modalState: Exclude<InfoModalState, null>;
    onClose: () => void;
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
            <div className="filter-modal dataset-info-modal">
                <div className="filter-modal-header">
                    <div>
                        <h2>{modalState.title}</h2>
                        <p className="muted">
                            {modalState.type === "filters"
                                ? "Подробности по условиям отбора этого датасета."
                                : "Полный список колонок, включенных в датасет."}
                        </p>
                    </div>

                    <button type="button" className="secondary-button" onClick={onClose}>
                        Закрыть
                    </button>
                </div>

                {modalState.type === "filters" ? (
                    modalState.filters.length === 0 ? (
                        <p className="muted">Для датасета не сохранено отдельных фильтров.</p>
                    ) : (
                        <div className="dataset-info-list">
                            {modalState.filters.map((filterItem) => (
                                <div className="dataset-info-item" key={filterItem.key}>
                                    <strong>{filterItem.label}</strong>
                                    <span>{filterItem.value}</span>
                                </div>
                            ))}
                        </div>
                    )
                ) : (
                    <div className="details-tags">
                        {modalState.columns.map((column) => (
                            <span className="detail-tag" key={`${column.id}-${column.fieldKey}`}>
                                {column.fieldLabel}
                            </span>
                        ))}
                    </div>
                )}
            </div>
        </div>
    );
}

function DatasetPreviewModal({
    datasetName,
    loading,
    preview,
    onClose,
}: {
    datasetName: string;
    loading: boolean;
    preview: DatasetPreview | null;
    onClose: () => void;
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
            <div className="filter-modal dataset-preview-modal">
                <div className="filter-modal-header">
                    <div>
                        <h2>{datasetName}</h2>
                        <p className="muted">
                            Предпросмотр сохраненного датасета. Показываем первые 25 строк из
                            готового CSV.
                        </p>
                    </div>

                    <button type="button" className="secondary-button" onClick={onClose}>
                        Закрыть
                    </button>
                </div>

                {loading ? (
                    <div className="preview-table-empty">Загрузка...</div>
                ) : !preview || preview.headers.length === 0 ? (
                    <div className="preview-table-empty">Предпросмотр пока недоступен.</div>
                ) : (
                    <>
                        <div className="preview-summary">
                            <div>
                                Колонок: <strong>{preview.headers.length}</strong>
                            </div>
                            <div>
                                Строк в окне: <strong>{preview.previewRowCount}</strong>
                            </div>
                        </div>

                        <div className="preview-table-shell">
                            <div className="preview-table-scroll">
                                <table className="preview-table">
                                    <thead>
                                        <tr>
                                            {preview.headers.map((header, index) => (
                                                <th key={`${header}-${index}`}>{header}</th>
                                            ))}
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {preview.rows.length === 0 ? (
                                            <tr>
                                                <td
                                                    className="preview-table-empty-row"
                                                    colSpan={preview.headers.length}
                                                >
                                                    В датасете пока нет строк.
                                                </td>
                                            </tr>
                                        ) : (
                                            preview.rows.map((row, rowIndex) => (
                                                <tr key={`${rowIndex}-${row[0] ?? "row"}`}>
                                                    {preview.headers.map((header, columnIndex) => (
                                                        <td key={`${rowIndex}-${columnIndex}`}>
                                                            {formatPreviewCellValue(
                                                                row[columnIndex],
                                                                header
                                                            )}
                                                        </td>
                                                    ))}
                                                </tr>
                                            ))
                                        )}
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </>
                )}
            </div>
        </div>
    );
}

function ProgressBar({ progress }: { progress: number }) {
    const normalized = Math.max(0, Math.min(100, progress));

    return (
        <div className="progress-bar" aria-hidden="true">
            <span style={{ width: `${normalized}%` }} />
        </div>
    );
}

function StatusPill({ status }: { status: string }) {
    const normalized = status.toLowerCase();
    const className =
        normalized === "completed"
            ? "status-pill status-pill-success"
            : normalized === "failed"
              ? "status-pill status-pill-danger"
              : normalized === "inprogress"
                ? "status-pill status-pill-info"
                : normalized === "notstarted"
                  ? "status-pill status-pill-muted"
                  : "status-pill status-pill-warning";

    return <span className={className}>{getStatusLabel(status)}</span>;
}

function findLatestJob(exportJobs: DatasetExportJob[], format: string) {
    return exportJobs.find((job) => job.format.toLowerCase() === normalizeFormat(format));
}

function normalizeFormat(format: string) {
    return format.toLowerCase() === "excel" ? "excel" : format.toLowerCase();
}

function isActiveStatus(status: string) {
    return status === "Pending" || status === "InProgress";
}

function getStatusLabel(status: string) {
    switch (status) {
        case "Completed":
            return "Готов";
        case "Failed":
            return "Ошибка";
        case "InProgress":
            return "В работе";
        case "Pending":
            return "В очереди";
        case "NotStarted":
            return "Не запускали";
        default:
            return status;
    }
}

function formatDate(value: string) {
    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return value;
    }

    return new Intl.DateTimeFormat("ru-RU", {
        dateStyle: "medium",
        timeStyle: "short",
    }).format(date);
}

function formatBytes(value?: number | null) {
    if (!value) {
        return "-";
    }

    if (value < 1024) {
        return `${value} Б`;
    }

    if (value < 1024 * 1024) {
        return `${(value / 1024).toFixed(1)} КБ`;
    }

    return `${(value / (1024 * 1024)).toFixed(1)} МБ`;
}

function formatPreviewCellValue(value: string | undefined, header: string) {
    if (!value) {
        return "-";
    }

    const displayKind = displayKindByLabel.get(header) ?? "text";

    if (displayKind === "medications") {
        return formatMedications(value);
    }

    if (displayKind === "json-array" || displayKind === "json-objects") {
        return formatJsonValue(value);
    }

    return value;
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
            return value;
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
