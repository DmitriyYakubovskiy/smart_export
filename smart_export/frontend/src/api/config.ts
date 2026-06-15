const defaultApiUrl = "http://localhost:5273/api";

export const API_URL = (
    import.meta.env.VITE_API_BASE_URL?.trim() || defaultApiUrl
).replace(/\/+$/, "");
