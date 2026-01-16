requireAuth();

const form = document.getElementById("accountForm");

const idInput = document.getElementById("accountId");
const accountNumberInput = document.getElementById("accountNumber");
const balanceInput = document.getElementById("balance");
const personSelect = document.getElementById("personId");

const params = new URLSearchParams(window.location.search);
const accountId = params.get("id");

document.addEventListener("DOMContentLoaded", async () => {
    await loadPersons();
    if (accountId) loadAccount(accountId);
});

async function loadPersons() {
    const persons = await apiRequest("/persons");
    persons.forEach(p => {
        personSelect.innerHTML += `<option value="${p.id}">${p.name}</option>`;
    });
}

async function loadAccount(id) {
    const a = await apiRequest(`/accounts/${id}`);
    idInput.value = a.id;
    accountNumberInput.value = a.accountNumber;
    balanceInput.value = a.balance;
    personSelect.value = a.personId;
}

form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const data = {
        accountNumber: accountNumberInput.value,
        balance: parseFloat(balanceInput.value),
        personId: parseInt(personSelect.value)
    };

    if (accountId) {
        await apiRequest(`/accounts/${accountId}`, "PUT", data);
    } else {
        await apiRequest("/accounts", "POST", data);
    }

    window.location.href = "accounts.html";
});
