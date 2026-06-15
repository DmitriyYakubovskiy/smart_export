import { useState } from "react";
import { registerUser } from "../api/authApi";

export function AdminCreateUserForm() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [role, setRole] = useState<"Admin" | "Director" | "User">("User");

    const [loading, setLoading] = useState(false);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    async function handleSubmit(e: React.FormEvent) {
        e.preventDefault();

        try {
            setLoading(true);
            setMessage("");
            setError("");

            await registerUser({
                email,
                password,
                role,
            });

            setMessage(`Пользователь ${email} успешно создан`);
            setEmail("");
            setPassword("");
            setRole("User");
        } catch (err) {
            console.error(err);

            if (err instanceof Error) {
                setError(err.message);
            } else {
                setError("Не удалось создать пользователя");
            }
        } finally {
            setLoading(false);
        }
    }

    return (
        <section className="card">
            <h2>Администрирование пользователей</h2>

            <form onSubmit={handleSubmit} className="admin-user-form">
                <label>
                    Email пользователя
                    <input
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        placeholder="user@smart-export.local"
                        required
                    />
                </label>

                <label>
                    Пароль
                    <input
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        placeholder="Минимум 6 символов"
                        required
                        minLength={6}
                    />
                </label>

                <label>
                    Роль
                    <select
                        value={role}
                        onChange={(e) => setRole(e.target.value as "Admin" | "Director" | "User")}
                    >
                        <option value="User">User</option>
                        <option value="Director">Director</option>
                        <option value="Admin">Admin</option>
                    </select>
                </label>

                <button type="submit" disabled={loading}>
                    {loading ? "Создание..." : "Создать пользователя"}
                </button>
            </form>

            {message !== "" && <p className="success">{message}</p>}
            {error !== "" && <p className="error">{error}</p>}
        </section>
    );
}
