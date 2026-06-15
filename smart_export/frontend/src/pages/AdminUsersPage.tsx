import { useEffect, useState } from "react";
import { AdminCreateUserForm } from "../components/AdminCreateUserForm";
import { changeUserRole, deleteUser, getUsers } from "../api/authApi";

import type { UserInfo } from "../api/authApi";

export function AdminUsersPage() {
    const [users, setUsers] = useState<UserInfo[]>([]);
    const [loading, setLoading] = useState(false);
    const [actionLoadingUserId, setActionLoadingUserId] = useState<string | null>(null);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    const currentEmail = localStorage.getItem("email");

    async function loadUsers() {
        try {
            setLoading(true);
            setError("");
            setMessage("");

            const result = await getUsers();
            setUsers(result);
        } catch (err) {
            console.error(err);

            if (err instanceof Error) {
                setError(err.message);
            } else {
                setError("Не удалось загрузить пользователей");
            }
        } finally {
            setLoading(false);
        }
    }

    async function handleChangeRole(userId: string, role: "Admin" | "Director" | "User") {
        try {
            setActionLoadingUserId(userId);
            setError("");
            setMessage("");

            await changeUserRole(userId, role);

            setMessage("Роль пользователя изменена");
            await loadUsers();
        } catch (err) {
            console.error(err);

            if (err instanceof Error) {
                setError(err.message);
            } else {
                setError("Не удалось изменить роль пользователя");
            }
        } finally {
            setActionLoadingUserId(null);
        }
    }

    async function handleDeleteUser(userId: string, email: string) {
        const confirmed = window.confirm(
            `Удалить пользователя ${email}? Это действие нельзя отменить.`
        );

        if (!confirmed) {
            return;
        }

        try {
            setActionLoadingUserId(userId);
            setError("");
            setMessage("");

            await deleteUser(userId);

            setMessage(`Пользователь ${email} удалён`);
            await loadUsers();
        } catch (err) {
            console.error(err);

            if (err instanceof Error) {
                setError(err.message);
            } else {
                setError("Не удалось удалить пользователя");
            }
        } finally {
            setActionLoadingUserId(null);
        }
    }

    useEffect(() => {
        const timer = window.setTimeout(() => {
            void loadUsers();
        }, 0);

        return () => window.clearTimeout(timer);
    }, []);

    return (
        <div className="page">
            <h1>Админ-панель</h1>

            <section className="card">
                <div className="section-header">
                    <div>
                        <h2>Пользователи системы</h2>
                        <p className="muted">
                            Здесь администратор может просматривать пользователей,
                            изменять роли и удалять учетные записи.
                        </p>
                    </div>

                    <button type="button" onClick={loadUsers} disabled={loading}>
                        {loading ? "Загрузка..." : "Обновить"}
                    </button>
                </div>

                {message !== "" && <p className="success">{message}</p>}
                {error !== "" && <p className="error">{error}</p>}

                {users.length === 0 && !loading ? (
                    <p className="muted">Пользователи не найдены.</p>
                ) : (
                    <table>
                        <thead>
                            <tr>
                                <th>Email</th>
                                <th>Имя пользователя</th>
                                <th>Роль</th>
                                <th>Действия</th>
                            </tr>
                        </thead>

                        <tbody>
                            {users.map((user) => {
                                const currentRole = user.roles.includes("Admin")
                                    ? "Admin"
                                    : user.roles.includes("Director")
                                      ? "Director"
                                      : "User";

                                const isCurrentUser = user.email === currentEmail;
                                const isLoading = actionLoadingUserId === user.id;

                                return (
                                    <tr key={user.id}>
                                        <td>
                                            {user.email}
                                            {isCurrentUser && (
                                                <span className="user-badge">Вы</span>
                                            )}
                                        </td>

                                        <td>{user.userName}</td>

                                        <td>
                                            <select
                                                value={currentRole}
                                                disabled={isLoading}
                                                onChange={(e) =>
                                                    handleChangeRole(
                                                        user.id,
                                                        e.target.value as "Admin" | "Director" | "User"
                                                    )
                                                }
                                            >
                                                <option value="User">User</option>
                                                <option value="Director">Director</option>
                                                <option value="Admin">Admin</option>
                                            </select>
                                        </td>

                                        <td>
                                            <div className="table-actions">
                                                <button
                                                    type="button"
                                                    className="danger-button"
                                                    disabled={isLoading || isCurrentUser}
                                                    onClick={() =>
                                                        handleDeleteUser(
                                                            user.id,
                                                            user.email
                                                        )
                                                    }
                                                >
                                                    {isLoading ? "..." : "Удалить"}
                                                </button>
                                            </div>
                                        </td>
                                    </tr>
                                );
                            })}
                        </tbody>
                    </table>
                )}
            </section>

            <AdminCreateUserForm />
        </div>
    );
}
