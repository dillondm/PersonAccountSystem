requireAuth();

document.addEventListener("DOMContentLoaded", loadPersons);

async function loadPersons() {
    const persons = await apiRequest("/persons");
    const tbody = document.getElementById("personsTableBody");
    tbody.innerHTML = "";

    persons.forEach(p => {
        tbody.innerHTML += `
            <tr>
                <td>${p.id}</td>
                <td>${p.name}</td>
                <td>${p.email}</td>
                <td>${p.phone}</td>
                <td>
                    <a href="persons-form.html?id=${p.id}" class="btn btn-sm btn-primary">Edit</a>
                    <button class="btn btn-sm btn-danger" onclick="deletePerson(${p.id})">Delete</button>
                </td>
            </tr>
        `;
    });
}

async function deletePerson(id) {
    if (!confirm("Delete this person?")) return;
    await apiRequest(`/persons/${id}`, "DELETE");
    loadPersons();
}
