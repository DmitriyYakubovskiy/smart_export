import { useState } from "react";
import { login } from "../api/authApi";

type LoginPageProps = {
    onLogin: () => void;
};

export function LoginPage({ onLogin }: LoginPageProps) {
    const [email, setEmail] = useState("admin@smart-export.local");
    const [password, setPassword] = useState("admin123");
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);

    async function handleSubmit(e: React.FormEvent) {
        e.preventDefault();

        try {
            setLoading(true);
            setError("");

            const result = await login({
                email,
                password,
            });

            localStorage.setItem("token", result.token);
            localStorage.setItem("email", result.email);
            localStorage.setItem("roles", JSON.stringify(result.roles));

            onLogin();
        } catch (err) {
            console.error(err);
            setError("Неверный email или пароль");
        } finally {
            setLoading(false);
        }
    }

    return (
        <div className="page">
            <section className="card login-card">
                <h1>Вход в систему</h1>

                <form onSubmit={handleSubmit} className="login-form">
                    <label>
                        Email
                        <input
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            placeholder="Введите email"
                        />
                    </label>

                    <label>
                        Пароль
                        <input
                            type="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            placeholder="Введите пароль"
                        />
                    </label>

                    <button type="submit" disabled={loading}>
                        {loading ? "Вход..." : "Войти"}
                    </button>
                </form>

                {error !== "" && <p className="error">{error}</p>}
            </section>
        </div>
    );
}