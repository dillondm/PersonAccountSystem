requireAuth();

const form = document.getElementById("personForm");

const idInput = document.getElementById("personId");
const nameInput = document.getElementById("fullName");
const emailInput = document.getElementById("email");
const phoneInput = document.getElementById("phone");

const params = new URLSearchParams(window.location.search);
const personId = params.get("id");

document.addEventListener("DOMContentLoaded", () => {
    if (personId) loadPerson(personId);
});

async function loadPerson(id) {
    const p = await apiRequest(`/persons/${id}`);
    idInput.value = p.id;
    nameInput.value = p.name;
    emailInput.value = p.email;
    phoneInput.value = p.phone;
}

form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const data = {
        name: nameInput.value,
        email: emailInput.value,
        phone: phoneInput.value
    };

    if (personId) {
        await apiRequest(`/persons/${personId}`, "PUT", data);
    } else {
        await apiRequest("/persons", "POST", data);
    }

    window.location.href = "persons.html";
});
