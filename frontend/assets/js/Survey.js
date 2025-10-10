const apiUrl = "http://localhost:5087/api/Survey";

function loadHTML(id, url) {
  return fetch(url)
    .then(res => res.text())
    .then(data => {
      document.getElementById(id).innerHTML = data;
      return true;
    })
    .catch(err => console.error("Error load:", url, err));
}

//Survey
let allSurveys = [];
function loadSurveys() {
  fetch("http://localhost:5087/api/Survey")
    .then(res => res.json())
    .then(data => {
      const container = document.getElementById("SurveyListContent");
      if (!container) return;

      container.innerHTML = "";
      if (data.length === 0) {
        container.innerHTML = "<p class='text-gray-500'>No data available</p>";
      } else {
        data.forEach(survey => {
          const div = document.createElement("div");
          div.className = "border rounded p-4";
          div.innerHTML = `
            <h3 class="font-bold">${survey.name}</h3>
            <p>${survey.description}</p>
            <p class="text-sm text-gray-500">Start: ${survey.startDate} - End: ${survey.endDate}</p>
          `;
          container.appendChild(div);
        });
      }
    })
    .catch(err => console.error("Error fetching surveys:", err));
}

function renderSurveyRows(surveys) {
  const tbody = document.querySelector("#surveyTable tbody");
  tbody.innerHTML = "";

  if (!surveys || surveys.length === 0) {
    tbody.innerHTML = `<tr><td colspan="5" class="text-center text-gray-500">No data</td></tr>`;
    return;
  }

  surveys.forEach((survey, index) => {
    const parseDate = (d) => {
      if (!d || d.startsWith("0001")) return "";
      return new Date(d).toISOString().split("T")[0];
    };

    const tr = document.createElement("tr");
    tr.className = "text-center hover:bg-gray-50 transition";

    tr.innerHTML = `
      <td class="border px-2 py-1">
        <button
          class="selectSurvey bg-[#5C67F7] text-white text-xs px-3 py-1 rounded hover:bg-[#4b54d3] transition"
          data-id="${survey.surveyId}"
          data-name="${survey.name}"
          data-description="${survey.description}"
          data-start="${survey.startDate}"
          data-end="${survey.endDate}">
          Select
        </button>
      </td>
      <td class="border px-2 py-1">${index + 1}</td>
      <td class="border px-2 py-1">${survey.surveyId}</td>
      <td class="border px-2 py-1">${survey.name}</td>
      <td class="border px-2 py-1">${survey.description || ""}</td>
    `;
    tbody.appendChild(tr)
  });

  document.querySelectorAll(".selectSurvey").forEach(btn => {
    btn.addEventListener("click", function () {
      document.getElementById("SurveyId").value = this.dataset.id;
      document.getElementById("Name").value = this.dataset.name;
      document.getElementById("Description").value = this.dataset.description;

      const parseDate = (d) => {
        if (!d || d.startsWith("0001")) return "";
        return new Date(d).toISOString().split("T")[0];
      };
      document.getElementById("StartDate").value = parseDate(this.dataset.start);
      document.getElementById("EndDate").value = parseDate(this.dataset.end);

      document.getElementById("surveyModal").classList.add("hidden");
      loadSurveyItemsBySurveyId(this.dataset.id);
      document.getElementById("Mode").value = "edit";
    });
  });
}

function loadSurveysItem() {
  fetch(apiUrl)
    .then(res => res.json())
    .then(data => {
      allSurveys = data;
      renderSurveyRows(allSurveys);

      const searchInput = document.getElementById("searchSurveyInput");
      if (searchInput) {
        searchInput.value = "";
        searchInput.oninput = function () {
          const keyword = this.value.toLowerCase();
          const filtered = allSurveys.filter(s =>
            s.surveyId.toString().includes(keyword) ||
            s.name.toLowerCase().includes(keyword) ||
            (s.description || "").toLowerCase().includes(keyword)
          );
          renderSurveyRows(filtered);
        };
      }
    })
    .catch(err => console.error("Error fetching surveys:", err));
}

function saveSurvey() {
  const surveyId = document.getElementById("SurveyId").value.trim();
  const startInput = document.getElementById("StartDate").value;
  const endInput = document.getElementById("EndDate").value;

  if (!surveyId) {
    alert("Survey ID  is required.");
    return;
  }
  if (!startInput){
    alert("StartDate is required.");
    return;
  }
  if (!endInput){
    alert("EndDate is required.");
    return;
  }

  const survey = {
    surveyId: document.getElementById("SurveyId").value.trim(),
    name: document.getElementById("Name").value.trim(),
    description: document.getElementById("Description").value.trim(),
    startDate: startInput,
    endDate: endInput
  };

  const isEdit = document.getElementById("Mode").value === "edit";
  let url = apiUrl;
  let method = "POST";

  if (isEdit) {
    url = `${apiUrl}/${encodeURIComponent(surveyId)}`;
    method = "PUT";
  }

  fetch(url, {
    method: method,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(survey)
  })
    .then(res => {
      if (!res.ok) {
        return res.text().then(t => {
          throw new Error(`${method} failed: ${t}`);
        });
      }
      return res.json().catch(() => ({}));
    })
    .then(() => {
      alert(isEdit ? "Survey updated successfully" : "Survey added successfully");
      loadSurveysItem();
      clearForm();
    })
    .catch(err => alert(err.message));
}

function deleteSurvey() {
  const surveyId = document.getElementById("SurveyId").value;
  if (!surveyId) {
    alert("No survey selected");
    return;
  }
  if (!confirm(`Delete survey ${surveyId}?`)) return;

  fetch(`${apiUrl}/${surveyId}`, { method: "DELETE" })
    .then(res => {
      if (!res.ok) throw new Error("Delete failed");
      alert("Survey deleted");
      clearForm();
      loadSurveysItem();
    })
    .catch(err => alert(err.message));
}

function clearForm() {
  document.getElementById("SurveyId").value = "";
  document.getElementById("Name").value = "";
  document.getElementById("Description").value = "";
  document.getElementById("StartDate").value = "";
  document.getElementById("EndDate").value = "";

  const mode = document.getElementById("Mode");
  if (mode) mode.value = "create";

  const tbody = document.getElementById("SurveyItem");
  if (tbody) {
    tbody.innerHTML = `<tr><td colspan="7" class="text-center text-gray-500">No Survey Selected</td></tr>`;
  }
}

//Survey Item
let allSurveyItems = [];

function loadSurveyItemsBySurveyId(SurveyId) {
  const tbody = document.getElementById("SurveyItem");

  if (!SurveyId) {
    tbody.innerHTML = `<tr><td colspan="7" class="text-center text-gray-500">No Survey Selected</td></tr>`;
    return;
  }

  fetch(`http://localhost:5087/api/SurveyItem/${SurveyId}/items`)
    .then(res => res.json())
    .then(data => {
      allSurveyItems = data;
      renderSurveyItems(data);

      const searchInput = document.getElementById("SurveyItemSearch");
      if (searchInput) {
        searchInput.value = "";
        searchInput.oninput = function () {
          const keyword = this.value.toLowerCase();
          const filtered = allSurveyItems.filter(i =>
            i.itemName.toLowerCase().includes(keyword) ||
            (i.description || "").toLowerCase().includes(keyword) ||
            i.itemId.toString().includes(keyword)
          );
          renderSurveyItems(filtered);
        };
      }
    })
    .catch(err => {
      console.error("Error fetching survey items:", err);
      tbody.innerHTML = `<tr><td colspan="7" class="text-center text-red-500">Failed to load survey items</td></tr>`;
    });
}

function renderSurveyItems(data) {
  const tbody = document.getElementById("SurveyItem");
  tbody.innerHTML = "";

  if (!data || data.length === 0) {
    tbody.innerHTML = `<tr><td colspan="7" class="text-center text-gray-500">No Survey Items</td></tr>`;
    return;
  }
  const withDetail = ["checkbox", "dropdown", "option"];

  data.forEach((item, index) => {
    const isWithDetail = withDetail.includes(item.itemType.toLowerCase());
    const row = `
                <tr class="hover:bg-gray-50">
                  <td class="px-4 py-2 border text-center flex gap-2 justify-center">
                    <button onclick='OpenEditItemModal(${JSON.stringify(item)})'
                      class="flex items-center gap-2 bg-blue-300 px-3 py-1 rounded hover:bg-blue-400">
                      <img src="./assets/images/edit.png" class="w-6 h-5" alt="edit">
                    </button>
                    <button onclick="deleteSurveyItem(${item.itemId}, '${item.surveyId}')"
                            class="flex items-center gap-2 bg-red-300 text-red-600 px-3 py-1 rounded hover:bg-red-400">
                      <img src="./assets/images/delete.png" class="w-6 h-5" alt="delete">
                    </button>
                  </td>
                <td class="px-4 py-2 border text-center">${index + 1}</td>
                  <td class="px-4 py-2 border text-center">${item.itemId}</td>
                  <td class="px-4 py-2 border">${item.itemName}</td>
                  <td class="px-4 py-2 border">${item.description}</td>
                  <td class="px-4 py-2 border text-center">${item.itemType}</td>
                  <td class="px-4 py-2 border text-center">
                    <input type="checkbox" ${item.mandatory ? "checked" : ""} disabled>
                  </td>
                  <td class="px-4 py-2 border text-center">
                    <button ${isWithDetail ?`onclick='openItemDetailModal(${JSON.stringify(item)})'` : "disabled"}
                            class="px-3 rounded text-white shadow ${isWithDetail ? "bg-[#5C67F7] hover:bg-[#4b55d8]" : "bg-gray-400 cursor-not-allowed"}">
                      Show Item
                    </button>
                  </td>
                </tr>
              `;
    tbody.innerHTML += row;
  });
}

function AddSurveyItem() {
  const SurveyId = document.getElementById("SurveyId").value;
  if (!SurveyId) {
    alert("Please select a survey first.");
    return;
  }

  const itemName = document.getElementById("NewItemName").value;
  const description = document.getElementById("NewItemDescription").value;
  const itemType = document.getElementById("NewItemType").value;
  const mandatory = document.getElementById("NewItemMandatory").checked;

  if (!itemName) {
    alert("Item Name is required.");
    return;
  }

  const newItem = { SurveyId, itemName, description, itemType, mandatory };

  fetch(`http://localhost:5087/api/SurveyItem/${SurveyId}/items`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(newItem)
  })
    .then(res => {
      if (res.ok) {
        alert("Survey item added successfully");
        document.getElementById("AddItemModal").classList.add("hidden");
        loadSurveyItemsBySurveyId(SurveyId);
        clearAddItemForm();
      } else {
        return res.text().then(text => {
          alert("Add failed: " + text);
        });
      }
    })
    .catch(err => {
      console.error("Error adding survey item:", err);
      alert("Error: " + err.message);
    });
}
function clearAddItemForm() {
  document.getElementById("NewItemName").value = "";
  document.getElementById("NewItemDescription").value = "";
  document.getElementById("NewItemType").value = "TEXT";
  document.getElementById("NewItemMandatory").checked = false;
}

function deleteSurveyItem(itemId, SurveyId) {
  if (!confirm(`Are you sure you want to delete item with ID ${itemId}?`)) return;

  fetch(`http://localhost:5087/api/SurveyItem/items/${itemId}`, {
    method: "DELETE"
  })
    .then(res => {
      if (res.ok) {
        alert("Survey item deleted successfully");
        loadSurveyItemsBySurveyId(SurveyId);
      } else {
        return res.text().then(text => {
          alert("Delete failed: " + text);
        });
      }
    })
    .catch(err => console.error("Error deleting survey item:", err));
}

function OpenEditItemModal(item) {
  document.getElementById("EditItemId").value = item.itemId;
  document.getElementById("EditItemName").value = item.itemName;
  document.getElementById("EditItemDescription").value = item.description;
  document.getElementById("EditItemType").value = item.itemType || "";
  document.getElementById("EditItemMandatory").checked = item.mandatory || false;

  document.getElementById("ItemModal").classList.remove("hidden");
}

function UpdateSurveyItem() {
  const itemId = document.getElementById("EditItemId").value;
  const itemName = document.getElementById("EditItemName").value;
  const description = document.getElementById("EditItemDescription").value;
  const itemType = document.getElementById("EditItemType").value;
  const mandatory = document.getElementById("EditItemMandatory").checked;
  const SurveyId = document.getElementById("SurveyId").value;

  if (!itemName) {
    alert("Item Name is required.");
    return;
  }

  const updatedItem = { itemId, itemName, description, itemType, mandatory };

  fetch(`http://localhost:5087/api/SurveyItem/items/${itemId}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(updatedItem)
  })
    .then(res => {
      if (res.ok) {
        alert("Survey item updated successfully");
        document.getElementById("ItemModal").classList.add("hidden");
        loadSurveyItemsBySurveyId(SurveyId);
      } else {
        return res.text().then(text => {
          alert("Update failed: " + text);
        });
      }
    })
    .catch(err => console.error("Error updating survey item:", err));
}

// Item Detail
function openItemDetailModal(item) {
  const id = item?.itemId ?? item?.ItemId ?? "";
  document.getElementById("DetailItemId").value = id;
  document.getElementById("DetailItemName").value = item?.itemName ?? item?.name ?? "";
  document.getElementById("DetailItemDescription").value = item?.description ?? "";
  document.getElementById("DetailItemType").value = item?.itemType ?? item?.type ?? "";

  document.getElementById("ItemDetailModal").classList.remove("hidden");
  loadItemDetails(item.itemId);
}
function loadItemDetails(itemId) {
  const tbody = document.getElementById("SurveyItemDetailList");

  if (!itemId) {
    tbody.innerHTML = `<tr><td colspan="3" class="text-center text-gray-500">No Item Selected</td></tr>`;
    return;
  }

  fetch(`http://localhost:5087/api/ItemDetail/${itemId}/details`)
    .then(res => {
      if (!res.ok) {
        throw new Error(`HTTP ${res.status} ${res.statusText}`);
      }
      return res.json();
    })
    .then(data => {
      allItemDetails = Array.isArray(data) ? data : [];
      renderItemDetails(allItemDetails);

      const searchInput = document.getElementById("SearchDetail");
      if (searchInput) {
        searchInput.value = "";
        searchInput.oninput = function () {
          const keyword = this.value.toLowerCase();
          const filtered = allItemDetails.filter(d =>
            (d.value || "").toLowerCase().includes(keyword) ||
            (d.itemDetailId || "").toString().includes(keyword)
          );
          renderItemDetails(filtered);
        };
      }
    })
    .catch(err => {
      console.error("Error loading item details:", err);
      tbody.innerHTML = `<tr><td colspan="3" class="text-center text-red-500">Failed to load details</td></tr>`;
    });
}
function openAddItemDetailForm(itemId) {
  document.getElementById("itemDetailFormModal").classList.remove("hidden");
  document.getElementById("itemDetailFormTitle").innerText = "Add Item Detail";
  document.getElementById("itemDetailId").value = "";
  document.getElementById("itemDetailValue").value = "";
  document.getElementById("itemDetailValue").dataset.itemId = itemId;
}
function SaveNewItemDetail() {
  const itemId = document.getElementById("DetailItemId").value;
  const value = document.getElementById("itemDetailValue").value;

  if(!value){
    alert("Value is required.");
    return;
  }

  fetch(`http://localhost:5087/api/ItemDetail/${itemId}/details`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ value })
  })  
  .then(res => {
      if (!res.ok) throw new Error("Failed to add detail");
      return res.text();
    })
    .then(() => {
      document.getElementById("itemDetailFormModal").classList.add("hidden");
      loadItemDetails(itemId);
      alert("Item detail added successfully");
      clearItemDetailForm();
    })
    .catch(err => console.error("Error adding item detail:", err));
}

function clearItemDetailForm(){
  document.getElementById("itemDetailValue").value = "";
  document.getElementById("itemDetailId").value = "";
}
function openEditItemDetailModal(detailId, value, itemId) {
  document.getElementById("EditDetailId").value = detailId;
  document.getElementById("EditDetailValue").value = value;
  document.getElementById("EditDetailItemId").value = itemId;

  document.getElementById("EditItemDetailModal").classList.remove("hidden");
}
function UpdateItemDetail() {
  const detailId = document.getElementById("EditDetailId").value;
  const value = document.getElementById("EditDetailValue").value;
  const itemId = document.getElementById("EditDetailItemId").value;

  if(!value){
    alert("Value is required.");
    return;
  }

  fetch(`http://localhost:5087/api/ItemDetail/details/${detailId}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ value })
  })
    .then(res => res.json())
    .then(() => {
      alert("Item detail updated successfully");
      document.getElementById("EditItemDetailModal").classList.add("hidden");
      loadItemDetails(itemId);
    })
    .catch(err => console.error("Error updating item detail:", err));
}
function deleteItemDetail(detailId, itemId) {
  if (!detailId) {
    alert("detailId kosong, cek field ID di renderItemDetails!");
    return;
  }

  if (!confirm(`Are you sure you want to delete item detail with ID ${detailId}?`)) return;

  fetch(`http://localhost:5087/api/ItemDetail/details/${detailId}`, {
    method: "DELETE"
  })
    .then(res => {
      if (res.ok) {
        alert("Item detail deleted successfully");
        loadItemDetails(itemId);
      } else {
        return res.text().then(text => {
          alert("Delete failed: " + text);
        });
      }
    })
    .catch(err => console.error("Error deleting item detail:", err));
}
function closeItemDetail() {
  document.getElementById("ItemDetailModal").classList.add("hidden");
}

let allItemDetails = [];

 function renderItemDetails(data) {
  const tbody = document.getElementById("SurveyItemDetailList");
  tbody.innerHTML = "";
  const itemId = document.getElementById("DetailItemId")?.value ?? "";

  if (!data || data.length === 0) {
    tbody.innerHTML = `<tr><td colspan="3" class="text-center text-gray-500 py-3">No Data</td></tr>`;
    return;
  }

  data.forEach((detail, index) => {
    const id = detail.itemDetailId;
    const value = detail.value ?? "";

    const row = `
                <tr>
                  <td class="px-4 py-2 border text-center w-40">
                    <div class="flex gap-2 justify-center">
                      <button onclick="openEditItemDetailModal('${id}', '${value.replace(/'/g, "\\'")}', '${itemId}')"
                        class="flex items-center gap-2 bg-blue-300 px-3 py-1 rounded hover:bg-blue-400">
                        <img src="./assets/images/edit.png" class="w-4 h-4" alt="edit">
                      </button>
                      <button onclick="deleteItemDetail('${detail.itemDetailId}', '${itemId}')"
                        class="flex items-center gap-2 bg-red-300 px-3 py-1 rounded hover:bg-red-400">
                        <img src="./assets/images/delete.png" class="w-4 h-4" alt="delete">
                      </button>
                    </div>
                  </td>
                  <td class="px-4 py-2 border text-center">${index + 1}</td>
                  <td class="px-4 py-2 border text-center">${value}</td>
                </tr>
              `;
    tbody.innerHTML += row;
  });
}
function closeEditItemDetailForm() {
  document.getElementById("EditItemDetailModal").classList.add("hidden");
}
console.log("Script loaded");

document.addEventListener("DOMContentLoaded", ()=> {
Promise.all([
  loadHTML("Navbar", "layouts/navbar.html"),
  loadHTML("Sidebar", "layouts/sidebar.html"),
  loadHTML("Footer", "layouts/footer.html")
]).then(() => {
  document.getElementById("btnSave")?.addEventListener("click", saveSurvey);
  document.getElementById("btnDelete")?.addEventListener("click", deleteSurvey);
  document.getElementById("btnBackToList")?.addEventListener("click", () => alert("Back to list"));
  document.getElementById("btnCancel")?.addEventListener("click", () => alert("Cancel clicked"));
  document.getElementById("btnApprove")?.addEventListener("click", () => alert("Approve clicked"));
  document.getElementById("btnReject")?.addEventListener("click", () => alert("Reject clicked"));
  document.getElementById("ReturnToEdit")?.addEventListener("click", () => alert("Return to edit"));

  document.getElementById("btnSaveNewItem")?.addEventListener("click", AddSurveyItem);
  document.getElementById("btnSaveEditItem")?.addEventListener("click", UpdateSurveyItem);
  document.getElementById("btnAddItemSave")?.addEventListener("click", () => {
    document.getElementById("AddItemModal").classList.remove("hidden");
  });
  document.getElementById("btnSearchSurvey")?.addEventListener("click", () => {
    document.getElementById("surveyModal").classList.remove("hidden");
    loadSurveysItem();
  });
  document.getElementById("btnSaveItemDetail")?.addEventListener("click", SaveNewItemDetail);
  document.getElementById("btnUpdateItemDetail")?.addEventListener("click", UpdateItemDetail);
  document.getElementById("btnCloseItemDetail")?.addEventListener("click", closeItemDetail);

  loadSurveys();
  loadSurveyItemsBySurveyId("");
});
});