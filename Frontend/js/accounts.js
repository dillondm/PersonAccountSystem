requireAuth();

document.addEventListener("DOMContentLoaded", loadAccounts);

async function loadAccounts() {
    const accounts = await apiRequest("/accounts");
    const tbody = document.getElementById("accountsTableBody");
    tbody.innerHTML = "";

    accounts.forEach(a => {
        tbody.innerHTML += `
            <tr>
                <td>${a.id}</td>
                <td>${a.accountNumber}</td>
                <td>${a.balance}</td>
                <td>${a.personId}</td>
                <td>
                    <a href="account-form.html?id=${a.id}" class="btn btn-sm btn-primary">Edit</a>
                    <button class="btn btn-sm btn-danger" onclick="deleteAccount(${a.id})">Delete</button>
                </td>
            </tr>
        `;
    });
}

async function deleteAccount(id) {
    if (!confirm("Delete this account?")) return;
    await apiRequest(`/accounts/${id}`, "DELETE");
    loadAccounts();
}
