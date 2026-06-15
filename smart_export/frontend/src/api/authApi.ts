import { API_URL } from "./config";

export interface LoginRequest {
    email: string;
    password: string;
}

export interface LoginResponse {
    token: string;
    email: string;
    roles: string[];
}

export interface RegisterUserRequest {
    email: string;
    password: string;
    role: "Admin" | "Director" | "User";
}

export async function login(request: LoginRequest): Promise<LoginResponse> {
    const response = await fetch(`${API_URL}/auth/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(request),
    });

    if (!response.ok) {
        throw new Error("Неверный email или пароль");
    }

    return await response.json();
}

export async function getMe() {
    const token = localStorage.getItem("token");

    const response = await fetch(`${API_URL}/auth/me`, {
        method: "GET",
        headers: {
            Authorization: `Bearer ${token}`,
        },
    });

    if (!response.ok) {
        throw new Error("Не удалось получить данные пользователя");
    }

    return await response.json();
}

export async function registerUser(request: RegisterUserRequest) {
    const token = localStorage.getItem("token");

    const response = await fetch(`${API_URL}/auth/register`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify(request),
    });

    if (response.status === 401) {
        throw new Error("Пользователь не авторизован");
    }

    if (response.status === 403) {
        throw new Error("Недостаточно прав. Добавлять пользователей может только администратор");
    }

    if (!response.ok) {
        const text = await response.text();
        throw new Error(text || "Не удалось создать пользователя");
    }

    return await response.json();
}

export async function changeUserRole(userId: string, role: "Admin" | "Director" | "User") {
    const token = localStorage.getItem("token");

    const response = await fetch(`${API_URL}/auth/users/${userId}/role`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify({ role }),
    });

    if (response.status === 401) {
        throw new Error("Пользователь не авторизован");
    }

    if (response.status === 403) {
        throw new Error("Недостаточно прав");
    }

    if (!response.ok) {
        const text = await response.text();
        throw new Error(text || "Не удалось изменить роль пользователя");
    }

    return await response.json();
}

export async function deleteUser(userId: string) {
    const token = localStorage.getItem("token");

    const response = await fetch(`${API_URL}/auth/users/${userId}`, {
        method: "DELETE",
        headers: {
            Authorization: `Bearer ${token}`,
        },
    });

    if (response.status === 401) {
        throw new Error("Пользователь не авторизован");
    }

    if (response.status === 403) {
        throw new Error("Недостаточно прав");
    }

    if (!response.ok) {
        const text = await response.text();
        throw new Error(text || "Не удалось удалить пользователя");
    }

    return await response.json();
}

export interface UserInfo {
    id: string;
    email: string;
    userName: string;
    roles: string[];
}

export async function getUsers(): Promise<UserInfo[]> {
    const token = localStorage.getItem("token");

    const response = await fetch(`${API_URL}/auth/users`, {
        method: "GET",
        headers: {
            Authorization: `Bearer ${token}`,
        },
    });

    if (response.status === 401) {
        throw new Error("Пользователь не авторизован");
    }

    if (response.status === 403) {
        throw new Error("Недостаточно прав");
    }

    if (!response.ok) {
        throw new Error("Не удалось загрузить пользователей");
    }

    return await response.json();
}
