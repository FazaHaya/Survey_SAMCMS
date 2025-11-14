const apiUrl = "http://localhost:5087/api/Survey";

console.log("Survey.js loaded (Razor Page Mode)");

document.addEventListener("DOMContentLoaded", () => {
    console.log(" DOM ready, loading surveys...");
    loadSurveys();
});

function loadSurveys() {
    fetch(apiUrl)
        .then(res => {
            console.log(" Fetch status:", res.status);
            return res.json();
        })
        .then(data => {
            console.log("Surveys received:", data);
            renderSurveyTable(data);
        })
        .catch(err => {
            console.error("Error loading surveys:", err);
            const tbody = document.getElementById("SurveyTableBody");
            if (tbody)
                tbody.innerHTML = `<tr><td colspan="4" class="text-center text-red-500 py-4">Failed to load surveys</td></tr>`;
        });
}

function renderSurveyTable(data) {
    const tbody = document.getElementById("SurveyTableBody");
    if (!tbody) {
        console.warn("Element #SurveyTableBody not found");
        return;
    }

    tbody.innerHTML = "";

    if (!data || data.length === 0) {
        tbody.innerHTML = `<tr><td colspan="4" class="text-center text-gray-500 py-4">No surveys found</td></tr>`;
        return;
    }

    data.forEach((survey, index) => {
        const tr = document.createElement("tr");
        tr.classList.add("hover:bg-gray-50");

        tr.innerHTML = `
            <td class="border px-4 py-2 text-center">${index + 1}</td>
            <td class="border px-4 py-2">${survey.name}</td>
            <td class="border px-4 py-2">${survey.description || "-"}</td>
            <td class="border px-4 py-2 text-center">
                <button 
                    class="bg-blue-500 text-white px-3 py-1 rounded hover:bg-blue-600 transition"
                    onclick="alert('Edit survey: ${survey.name}')">
                    Edit
                </button>
            </td>
        `;
        tbody.appendChild(tr);
    });
}

document.addEventListener("DOMContentLoaded", function () {
    const searchIcon = document.getElementById("btnSearchSurvey");
    if (searchIcon) {
        searchIcon.addEventListener("click", function () {
            openSurveyModal();
        });
    }
});

function openSurveyModal() {
    const modal = document.getElementById("surveyModal");
    if (modal) modal.classList.remove("hidden");

    const tbody = document.getElementById("SurveyModalBody");
    if (tbody) tbody.innerHTML = `<tr><td colspan="4" class="text-center text-gray-500 py-2">Loading...</td></tr>`;

    fetch(apiUrl)
        .then(res => res.json())
        .then(data => renderSurveyModalTable(data))
        .catch(err => {
            console.error("Error loading surveys in modal:", err);
            tbody.innerHTML = `<tr><td colspan="4" class="text-center text-red-500 py-2">Failed to load surveys</td></tr>`;
        });
}

function closeSurveyModal() {
    const modal = document.getElementById("surveyModal");
    if (modal) modal.classList.add("hidden");
}

function renderSurveyModalTable(data) {
    const tbody = document.getElementById("SurveyModalBody");
    tbody.innerHTML = "";

    if (!data || data.length === 0) {
        tbody.innerHTML = `<tr><td colspan="4" class="text-center text-gray-500 py-4">No surveys found</td></tr>`;
        return;
    }

    data.forEach((survey, index) => {
        const tr = document.createElement("tr");
        tr.classList.add("hover:bg-gray-50", "text-center");

        tr.innerHTML = `
            <td class="border px-2 py-1">
                <button 
                    class="bg-blue-500 text-white px-3 py-1 rounded hover:bg-blue-600 transition"
                    onclick="selectSurvey('${survey.surveyId}', '${survey.name}', '${survey.description || ""}')">
                    Select
                </button>
            </td>
            <td class="border px-2 py-1">${survey.surveyId}</td>
            <td class="border px-2 py-1">${survey.name}</td>
            <td class="border px-2 py-1">${survey.description || "-"}</td>
        `;
        tbody.appendChild(tr);
    });
}

function selectSurvey(id, name, description) {
    document.getElementById("SurveyId").value = id;
    document.getElementById("Name").value = name;
    document.getElementById("Description").value = description;
    closeSurveyModal();
}