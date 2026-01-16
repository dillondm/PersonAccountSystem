const API_BASE_URL = "https://localhost:7065/api"; 

function getToken() {
    return localStorage.getItem("jwt");
}

function logout() {
    localStorage.removeItem("jwt");
    window.location.href = "login.html";
}

function requireAuth() {
    if (!getToken()) {
        window.location.href = "login.html";
    }
}

async function apiRequest(endpoint, method = "GET", data = null) {
    const headers = {
        "Content-Type": "application/json"
    };

    const token = getToken();
    if (token) {
        headers["Authorization"] = `Bearer ${token}`;
    }

    const options = {
        method,
        headers
    };

    if (data) {
        options.body = JSON.stringify(data);
    }

    const response = await fetch(`${API_BASE_URL}${endpoint}`, options);

    if (response.status === 401) {
        logout();
        return;
    }

    if (!response.ok) {
        const msg = await response.text();
        throw new Error(msg || "API Error");
    }

    return response.status === 204 ? null : response.json();
}
