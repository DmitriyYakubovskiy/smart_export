import type { AnamnesisFilter } from "./anamnesisApi";
import { API_URL } from "./config";

export type CreateDatasetRequest = AnamnesisFilter & {
    name?: string;
    fields: string[];
};

export type DatasetHistoryItem = {
    id: number;
    name: string;
    createdAtUtc: string;
    createdByEmail?: string | null;
    itemCount: number;
    fieldCount: number;
    generationStatus: string;
    generationProgress: number;
    generationMessage?: string | null;
    sourceCsvAvailable: boolean;
};

export type DatasetColumn = {
    id: number;
    fieldKey: string;
    fieldLabel: string;
    sortOrder: number;
};

export type DatasetAppliedFilter = {
    key: string;
    label: string;
    value: string;
};

export type DatasetExportJob = {
    id: number;
    format: string;
    status: string;
    progress: number;
    message?: string | null;
    requestedAtUtc: string;
    startedAtUtc?: string | null;
    completedAtUtc?: string | null;
    fileName?: string | null;
    fileSizeBytes?: number | null;
};

export type DatasetPreview = {
    headers: string[];
    rows: string[][];
    previewRowCount: number;
};

export type DatasetDetails = {
    id: number;
    name: string;
    createdAtUtc: string;
    createdByEmail?: string | null;
    itemCount: number;
    generationStatus: string;
    generationProgress: number;
    generationMessage?: string | null;
    generationStartedAtUtc?: string | null;
    generationCompletedAtUtc?: string | null;
    sourceCsvAvailable: boolean;
    sourceCsvSizeBytes?: number | null;
    columns: DatasetColumn[];
    appliedFilters: DatasetAppliedFilter[];
    anamnesisIds: number[];
    exportJobs: DatasetExportJob[];
};

function getAuthHeaders(): HeadersInit {
    const token = localStorage.getItem("token");

    if (!token) {
        return {
            "Content-Type": "application/json",
        };
    }

    return {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
    };
}

function handleUnauthorized(response: Response) {
    if (response.status !== 401) {
        return;
    }

    localStorage.removeItem("token");
    localStorage.removeItem("email");
    localStorage.removeItem("roles");
    window.location.reload();
    throw new Error("РџРѕР»СЊР·РѕРІР°С‚РµР»СЊ РЅРµ Р°РІС‚РѕСЂРёР·РѕРІР°РЅ");
}

export async function createDataset(payload: CreateDatasetRequest) {
    const response = await fetch(`${API_URL}/datasets`, {
        method: "POST",
        headers: getAuthHeaders(),
        body: JSON.stringify(payload),
    });

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error(await safeReadError(response));
    }

    return (await response.json()) as DatasetHistoryItem;
}

export async function getDatasetHistory() {
    const response = await fetch(`${API_URL}/datasets`, {
        method: "GET",
        headers: getAuthHeaders(),
    });

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error(await safeReadError(response));
    }

    return (await response.json()) as DatasetHistoryItem[];
}

export async function getDatasetDetails(datasetId: number) {
    const response = await fetch(`${API_URL}/datasets/${datasetId}`, {
        method: "GET",
        headers: getAuthHeaders(),
    });

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error(await safeReadError(response));
    }

    return (await response.json()) as DatasetDetails;
}

export async function getDatasetPreview(datasetId: number, take = 25) {
    const response = await fetch(`${API_URL}/datasets/${datasetId}/preview?take=${take}`, {
        method: "GET",
        headers: getAuthHeaders(),
    });

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error(await safeReadError(response));
    }

    return (await response.json()) as DatasetPreview;
}

export async function createDatasetExport(datasetId: number, format: "excel" | "csv" | "spss") {
    const response = await fetch(`${API_URL}/datasets/${datasetId}/exports`, {
        method: "POST",
        headers: getAuthHeaders(),
        body: JSON.stringify({ format }),
    });

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error(await safeReadError(response));
    }

    return (await response.json()) as DatasetExportJob;
}

export async function downloadDatasetExport(datasetId: number, exportJob: DatasetExportJob) {
    const response = await fetch(
        `${API_URL}/datasets/${datasetId}/exports/${exportJob.id}/download`,
        {
            method: "GET",
            headers: getAuthHeaders(),
        }
    );

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error(await safeReadError(response));
    }

    const blob = await response.blob();
    const url = window.URL.createObjectURL(blob);
    const fileName = exportJob.fileName ?? buildFallbackFileName(datasetId, exportJob.format);

    const link = document.createElement("a");
    link.href = url;
    link.download = fileName;
    link.click();

    window.URL.revokeObjectURL(url);
}

function buildFallbackFileName(datasetId: number, format: string) {
    switch (format.toLowerCase()) {
        case "excel":
            return `dataset_${datasetId}.xlsx`;
        case "spss":
            return `dataset_${datasetId}_spss.csv`;
        default:
            return `dataset_${datasetId}.csv`;
    }
}

async function safeReadError(response: Response) {
    try {
        const data = await response.json();
        return typeof data?.message === "string" ? data.message : "РћС€РёР±РєР° СЂР°Р±РѕС‚С‹ СЃ РґР°С‚Р°СЃРµС‚РѕРј";
    } catch {
        return "РћС€РёР±РєР° СЂР°Р±РѕС‚С‹ СЃ РґР°С‚Р°СЃРµС‚РѕРј";
    }
}
