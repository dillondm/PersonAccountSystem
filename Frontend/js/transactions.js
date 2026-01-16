requireAuth();

document.addEventListener("DOMContentLoaded", loadTransactions);

async function loadTransactions() {
    const transactions = await apiRequest("/transactions");
    const tbody = document.getElementById("transactionsTableBody");
    tbody.innerHTML = "";

    transactions.forEach(t => {
        tbody.innerHTML += `
            <tr>
                <td>${t.id}</td>
                <td>${t.amount}</td>
                <td>${t.type}</td>
                <td>${new Date(t.date).toLocaleDateString()}</td>
                <td>${t.accountId}</td>
                <td>
                    <a href="transaction-form.html?id=${t.id}" class="btn btn-sm btn-primary">Edit</a>
                    <button class="btn btn-sm btn-danger" onclick="deleteTransaction(${t.id})">Delete</button>
                </td>
            </tr>
        `;
    });
}

async function deleteTransaction(id) {
    if (!confirm("Delete this transaction?")) return;
    await apiRequest(`/transactions/${id}`, "DELETE");
    loadTransactions();
}
