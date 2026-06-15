import { useState } from "react";
import { DatasetExportPage } from "./pages/DatasetExportPage";
import { DatasetHistoryPage } from "./pages/DatasetHistoryPage";
import { LoginPage } from "./pages/LoginPage";
import { AdminUsersPage } from "./pages/AdminUsersPage";
import { AnamnesesPage } from "./pages/AnamnesesPage";
import { Navbar } from "./components/Navbar";
import "./index.css";

type PageName = "dataset" | "datasetHistory" | "anamneses" | "adminUsers";

function App() {
    const [isAuthorized, setIsAuthorized] = useState<boolean>(() => {
        return localStorage.getItem("token") !== null;
    });

    const [currentPage, setCurrentPage] = useState<PageName>("dataset");
    const [selectedDatasetId, setSelectedDatasetId] = useState<number | null>(null);

    const roles = JSON.parse(localStorage.getItem("roles") ?? "[]") as string[];
    const isAdmin = roles.includes("Admin");

    function handleLogin() {
        setIsAuthorized(true);
        setCurrentPage("dataset");
    }

    function handleLogout() {
        localStorage.removeItem("token");
        localStorage.removeItem("email");
        localStorage.removeItem("roles");

        setIsAuthorized(false);
        setCurrentPage("dataset");
    }

    function handleNavigate(page: PageName) {
        if (page === "adminUsers" && !isAdmin) {
            setCurrentPage("dataset");
            return;
        }

        setCurrentPage(page);
    }

    function handleDatasetCreated(datasetId: number) {
        setSelectedDatasetId(datasetId);
        setCurrentPage("datasetHistory");
    }

    function handleOpenDataset(datasetId: number | null) {
        setSelectedDatasetId(datasetId);
        setCurrentPage("datasetHistory");
    }

    if (!isAuthorized) {
        return <LoginPage onLogin={handleLogin} />;
    }

    return (
        <>
            <Navbar
                currentPage={currentPage}
                onNavigate={handleNavigate}
                onLogout={handleLogout}
            />

            {currentPage === "dataset" && (
                <DatasetExportPage onDatasetCreated={handleDatasetCreated} />
            )}
            {currentPage === "datasetHistory" && (
                <DatasetHistoryPage
                    selectedDatasetId={selectedDatasetId}
                    onSelectDataset={handleOpenDataset}
                />
            )}
            {currentPage === "anamneses" && <AnamnesesPage />}
            {currentPage === "adminUsers" && isAdmin && <AdminUsersPage />}
        </>
    );
}

export default App;
