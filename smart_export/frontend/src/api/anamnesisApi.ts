import { API_URL } from "./config";

export interface AnamnesisFilter {
    disease?: string;
    stElevationType?: string;
    qWaveType?: string;
    myocardialInfarctionType?: string;
    localization?: string;
    severityClass?: string;
    cagPerformed?: boolean;
    cagResult?: string;
    cagDateFrom?: string;
    cagDateTo?: string;
    maxBp?: string;
    creatinineFrom?: number;
    creatinineTo?: number;
    glucoseFrom?: number;
    glucoseTo?: number;
    searchText?: string;
    dateFrom?: string;
    dateTo?: string;
    checkpointMode?: "ALL" | "FIRST_LAST" | "REGULAR" | "LATEST";
    minIntervalDays?: number;
    periodMonths?: number;
    toleranceDays?: number;
    allowedMissingPoints?: number;
    onlyInvalid?: boolean;
    page: number;
    pageSize: number;
    fieldFilters?: FieldFilter[];
}

export type FieldFilter = {
    fieldKey: string;
    operator: string;
    value?: string;
    valueTo?: string;
};

export type AnamnesisListItem = {
    id: number;
    values: Record<string, unknown>;
    invalidColumns: string[];
    requiresReview: boolean;
    reviewApproved: boolean;
    reviewApprovedAtUtc?: string | null;
};

export type AnamnesisSearchResponse = {
    totalCount: number;
    page: number;
    pageSize: number;
    items: AnamnesisListItem[];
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

export async function searchAnamneses(filter: AnamnesisFilter) {
    const response = await fetch(`${API_URL}/anamneses/search`, {
        method: "POST",
        headers: getAuthHeaders(),
        body: JSON.stringify(filter),
    });

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error("РћС€РёР±РєР° Р·Р°РіСЂСѓР·РєРё Р°РЅР°РјРЅРµР·РѕРІ");
    }

    return (await response.json()) as AnamnesisSearchResponse;
}

export async function approveAnamnesis(anamnesisId: number) {
    const response = await fetch(`${API_URL}/anamneses/${anamnesisId}/approve`, {
        method: "POST",
        headers: getAuthHeaders(),
    });

    handleUnauthorized(response);

    if (!response.ok) {
        throw new Error("РќРµ СѓРґР°Р»РѕСЃСЊ РѕРґРѕР±СЂРёС‚СЊ Р°РЅР°РјРЅРµР·");
    }

    return await response.json();
}
