type PageName = "dataset" | "datasetHistory" | "anamneses" | "adminUsers";

type NavbarProps = {
    currentPage: PageName;
    onNavigate: (page: PageName) => void;
    onLogout: () => void;
};

export function Navbar({ currentPage, onNavigate, onLogout }: NavbarProps) {
    const email = localStorage.getItem("email");
    const roles = JSON.parse(localStorage.getItem("roles") ?? "[]") as string[];
    const isAdmin = roles.includes("Admin");

    return (
        <header className="navbar">
            <div className="navbar-left">
                <div className="navbar-logo">Smart Export</div>

                <nav className="navbar-links">
                    <button
                        type="button"
                        className={
                            currentPage === "dataset"
                                ? "nav-link nav-link-active"
                                : "nav-link"
                        }
                        onClick={() => onNavigate("dataset")}
                    >
                        {"\u0414\u0430\u0442\u0430\u0441\u0435\u0442"}
                    </button>

                    <button
                        type="button"
                        className={
                            currentPage === "anamneses"
                                ? "nav-link nav-link-active"
                                : "nav-link"
                        }
                        onClick={() => onNavigate("anamneses")}
                    >
                        {"\u0410\u043d\u0430\u043c\u043d\u0435\u0437\u044b"}
                    </button>

                    <button
                        type="button"
                        className={
                            currentPage === "datasetHistory"
                                ? "nav-link nav-link-active"
                                : "nav-link"
                        }
                        onClick={() => onNavigate("datasetHistory")}
                    >
                        {"\u0418\u0441\u0442\u043e\u0440\u0438\u044f \u0434\u0430\u0442\u0430\u0441\u0435\u0442\u043e\u0432"}
                    </button>

                    {isAdmin && (
                        <button
                            type="button"
                            className={
                                currentPage === "adminUsers"
                                    ? "nav-link nav-link-active"
                                    : "nav-link"
                            }
                            onClick={() => onNavigate("adminUsers")}
                        >
                            {"\u0410\u0434\u043c\u0438\u043d-\u043f\u0430\u043d\u0435\u043b\u044c"}
                        </button>
                    )}
                </nav>
            </div>

            <div className="navbar-user">
                <div className="navbar-user-info">
                    <span>{email}</span>
                    <small>{roles.join(", ")}</small>
                </div>

                <button type="button" className="logout-button" onClick={onLogout}>
                    {"\u0412\u044b\u0439\u0442\u0438"}
                </button>
            </div>
        </header>
    );
}
