requireAuth();

const form = document.getElementById("transactionForm");

const idInput = document.getElementById("transactionId");
const amountInput = document.getElementById("amount");
const typeInput = document.getElementById("type");
const dateInput = document.getElementById("date");
const accountSelect = document.getElementById("accountId");

const params = new URLSearchParams(window.location.search);
const transactionId = params.get("id");

document.addEventListener("DOMContentLoaded", async () => {
    await loadAccounts();
    if (transactionId) loadTransaction(transactionId);
});

async function loadAccounts() {
    const accounts = await apiRequest("/accounts");
    accounts.forEach(a => {
        accountSelect.innerHTML += `
            <option value="${a.id}">
                ${a.accountNumber}
            </option>`;
    });
}

async function loadTransaction(id) {
    const t = await apiRequest(`/transactions/${id}`);
    idInput.value = t.id;
    amountInput.value = t.amount;
    typeInput.value = t.type;
    dateInput.value = t.date.split("T")[0];
    accountSelect.value = t.accountId;
}

form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const data = {
        amount: parseFloat(amountInput.value),
        type: typeInput.value,
        date: dateInput.value,
        accountId: parseInt(accountSelect.value)
    };

    if (transactionId) {
        await apiRequest(`/transactions/${transactionId}`, "PUT", data);
    } else {
        await apiRequest("/transactions", "POST", data);
    }

    window.location.href = "transactions.html";
});
