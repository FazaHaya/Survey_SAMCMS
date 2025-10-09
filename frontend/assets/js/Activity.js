const apiUrl = "http://localhost:5087/api/Activity";
const apiItemUrl = "http://localhost:5087/api/ActivityItem";

function loadHTML(id, url) {
  return fetch(url)
    .then(res => res.text())
    .then(data => {
      document.getElementById(id).innerHTML = data;
      return true;
    })
    .catch(err => console.error("Error loading:", url, err));
}

const activityModal = document.getElementById("activityModal");
const activityTableBody = document.getElementById("activityTableBody");
const searchActivityInput = document.getElementById("searchActivityInput");

function openActivityModal() {
  activityModal.classList.remove("hidden");
  loadActivityList();
}

function closeActivityModal() {
  activityModal.classList.add("hidden");
}

function loadActivityList(search = "") {
  const url = apiUrl + (search ? `?search=${search}` : "");
  activityTableBody.innerHTML = `
    <tr><td colspan="5" class="text-center text-gray-500 py-2">Loading...</td></tr>
  `;
  fetch(url)
    .then(res => res.json())
    .then(data => {
      const filtered = search
        ? data.filter(item =>
            (item.activityId && item.activityId.toLowerCase().includes(search.toLowerCase())) ||
            (item.description && item.description.toLowerCase().includes(search.toLowerCase()))
          )
        : data;

      if (!filtered.length) {
        activityTableBody.innerHTML = `
          <tr><td colspan="5" class="text-center text-gray-500 py-2">No data found</td></tr>
        `;
        return;
      }

      const rows = filtered
        .map((item, index) => `
          <tr class="hover:bg-gray-100 text-center">
            <td class="border px-2 py-1">
              <button
                class="bg-[#5C67F7] text-white text-xs px-2 py-1 rounded selectActivityBtn"
                data-activity='${JSON.stringify(item)}'>
                Select
              </button>
            </td>
            <td class="border px-2 py-1">${index + 1}</td>
            <td class="border px-2 py-1">${item.activityId || "-"}</td>
            <td class="border px-2 py-1">${item.description || "-"}</td>
          </tr>
        `)
        .join("");

      activityTableBody.innerHTML = rows;
      document.querySelectorAll(".selectActivityBtn").forEach(btn => {
        btn.addEventListener("click", function () {
          const activity = JSON.parse(this.getAttribute("data-activity"));
          selectActivity(activity);
        });
      });
    })
    .catch(err => {
      console.error("Error loading activity:", err);
      activityTableBody.innerHTML = `
        <tr><td colspan="5" class="text-center text-red-500 py-2">Error loading data</td></tr>
      `;
    });
}

function selectActivity(activity) {
  document.getElementById("ActivityId").value = activity.activityId || "";
  document.getElementById("AreaId").value = activity.areaId || "";
  document.getElementById("Description").value = activity.description || "";
  document.getElementById("ActivityOption").value = activity.activityOption || "";
  document.getElementById("ActivityType").value = activity.activityType || "";
  document.getElementById("FromDate").value = activity.fromDate ? activity.fromDate.split("T")[0] : "";
  document.getElementById("ToDate").value = activity.toDate ? activity.toDate.split("T")[0] : "";
  document.getElementById("IsActive").checked = !!activity.active;
  document.getElementById("IsPhoto").checked = !!activity.isPhoto;
  renderActivityItems(activity.activityItems || []);
  document.getElementById("Mode").value = "edit";
  closeActivityModal();
}

function saveActivity() {
  const mode = document.getElementById("Mode").value;
  const activityId = document.getElementById("ActivityId").value.trim();
  const areaId = document.getElementById("AreaId").value.trim();
  const description = document.getElementById("Description").value.trim();
  const activityOption = document.getElementById("ActivityOption").value.trim();
  const activityType = document.getElementById("ActivityType").value.trim();
  const fromDate = document.getElementById("FromDate").value;
  const toDate = document.getElementById("ToDate").value;
  const isActive = document.getElementById("IsActive").checked;
  const isPhoto = document.getElementById("IsPhoto").checked;

  if (!activityId) {
    alert("Activity ID is required");
    return;
  }

  const payload = {
    activityId,
    areaId,
    description,
    activityOption,
    activityType,
    fromDate,
    toDate,
    active: isActive,
    isPhoto
  };

  const fetchOptions = {
    method: mode === "edit" ? "PUT" : "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload)
  };

  const url = mode === "edit" ? apiUrl + "/" + encodeURIComponent(activityId) : apiUrl;

  fetch(url, fetchOptions)
    .then(res => {
      if (!res.ok) throw new Error("Failed");
      return res.json();
    })
    .then(() => {
      alert(`Activity ${mode === "edit" ? "updated" : "added"} successfully`);
      clearActivityForm();
      renderActivityItems([]);
      loadActivityList();
      document.getElementById("Mode").value = "create";
    })
    .catch(err => {
      console.error("Error:", err);
      alert(`Failed to ${mode === "edit" ? "update" : "add"} Activity`);
    });
}

function clearActivityForm() {
  document.getElementById("ActivityId").value = "";
  document.getElementById("AreaId").value = "";
  document.getElementById("Description").value = "";
  document.getElementById("ActivityOption").selectedIndex = 0;
  document.getElementById("ActivityType").selectedIndex = 0;
  document.getElementById("FromDate").value = "";
  document.getElementById("ToDate").value = "";
  document.getElementById("IsActive").checked = false;
  document.getElementById("IsPhoto").checked = false;
  document.getElementById("Mode").value = "create";
  renderActivityItems([]);
}

function deleteActivity() {
  const activityId = document.getElementById("ActivityId").value.trim();
  if (!activityId) {
    alert("Please select an Activity first before deleting.");
    return;
  }
  if (!confirm(`Are you sure you want to delete Activity ID: ${activityId}?`)) return;

  fetch(apiUrl + "/" + encodeURIComponent(activityId), { method: "DELETE" })
    .then(res => {
      if (!res.ok) throw new Error("Failed to delete Activity");
      alert("Activity deleted successfully");
      clearActivityForm();
      loadActivityList();
    })
    .catch(err => {
      console.error("Error deleting Activity:", err);
      alert("Failed to delete Activity");
    });
}

function renderActivityItems(items) {
  const tableBody = document.getElementById("ActivityItemList");
  if (!tableBody) return;
  tableBody.innerHTML = "";

  if (!items || items.length === 0) {
    tableBody.innerHTML = `
      <tr><td colspan="5" class="text-gray-500 py-3">No Activity Items Found</td></tr>
    `;
    return;
  }

  items.forEach((item, index) => {
    const row = `
      <tr class="hover:bg-gray-50"> 
        <td class="px-4 py-2 border text-center flex gap-2 justify-center">
          <button onclick='OpenEditItemModal(${JSON.stringify(item)})'
            class="flex items-center gap-2 bg-blue-300 px-3 py-1 rounded hover:bg-blue-400">
            <img src="./assets/images/edit.png" class="w-6 h-5" alt="edit">
          </button>
          <button onclick="deleteActivityItem('${item.activityItemId}', '${item.activityId}')"
            class="flex items-center gap-2 bg-red-300 text-red-600 px-3 py-1 rounded hover:bg-red-400">
            <img src="./assets/images/delete.png" class="w-6 h-5" alt="delete">
          </button>
        </td>
        <td class="border px-4 py-2">${index + 1}</td>
        <td class="border px-4 py-2">${item.typeItem || "-"}</td>
        <td class="border px-4 py-2">${item.itemId || "-"}</td>
        <td class="border px-4 py-2">${item.description || "-"}</td>
      </tr>
    `;
    tableBody.innerHTML += row;
  });
}

function loadActivityItems(activityId, search = "") {
  const tableBody = document.getElementById("ActivityItemList");
  tableBody.innerHTML = `<tr><td colspan="5" class="text-center text-gray-500 py-2">Loading items...</td></tr>`;

  fetch(apiItemUrl)
    .then(res => res.json())
    .then(data => {
      let filtered = data.filter(i => i.activityId === activityId);
      if (search) {
        const keyword = search.toLowerCase();
        filtered = filtered.filter(i =>
          (i.typeItem && i.typeItem.toLowerCase().includes(keyword)) ||
          (i.itemId && i.itemId.toLowerCase().includes(keyword)) ||
          (i.description && i.description.toLowerCase().includes(keyword))
        );
      }
      renderActivityItems(filtered);
    })
    .catch(err => {
      console.error("Error loading Activity Item:", err);
      tableBody.innerHTML = `<tr><td colspan="5" class="text-red-500 py-2 text-center">Error loading items</td></tr>`;
    });
}

function OpenEditItemModal(item) {
  document.getElementById("activityItemModal").classList.remove("hidden");
  document.getElementById("TypeItem").value = item.typeItem || "";
  document.getElementById("ActivityItemId").value = item.itemId || "";
  document.getElementById("ItemDescription").value = item.description || "";
  document.getElementById("btnSaveActivityItem").setAttribute("data-mode", "edit");
  document.getElementById("btnSaveActivityItem").setAttribute("data-id", item.activityItemId);
}

function saveActivityItem() {
  const mode = document.getElementById("btnSaveActivityItem").getAttribute("data-mode") || "add";
  const itemIdEdit = document.getElementById("btnSaveActivityItem").getAttribute("data-id") || "";
  const activityId = document.getElementById("ActivityId").value.trim();
  const typeItem = document.getElementById("TypeItem").value.trim();
  const itemId = document.getElementById("ActivityItemId").value.trim();
  const description = document.getElementById("ItemDescription").value.trim();

  if (!activityId) {
    alert("Please select a Activity first.");
    return;
  }
  if (!itemId) {
    alert("Activity Item Id is required");
    return;
  }

  const payload = { activityId, typeItem, itemId, description };
  const url = mode === "edit" ? apiItemUrl + "/" + encodeURIComponent(itemIdEdit) : apiItemUrl;
  const method = mode === "edit" ? "PUT" : "POST";

  fetch(url, {
    method,
    headers: { "content-type": "application/json" },
    body: JSON.stringify(payload)
  })
    .then(res => {
      if (!res.ok) throw new Error("Failed to save Activity Item");
      return res.text();
    })
    .then(text => (text ? JSON.parse(text) : {}))
    .then(() => {
      alert(`Activity Item ${mode === "edit" ? "updated" : "added"} successfully`);
      document.getElementById("TypeItem").value = "";
      document.getElementById("ActivityItemId").value = "";
      document.getElementById("ItemDescription").value = "";
      loadActivityItems(activityId);
      document.getElementById("activityItemModal").classList.add("hidden");
      document.getElementById("btnSaveActivityItem").removeAttribute("data-mode");
      document.getElementById("btnSaveActivityItem").removeAttribute("data-id");
    })
    .catch(err => {
      console.error("Error saving Activity Item:", err);
      alert("Failed to save Activity Item");
    });
}

function deleteActivityItem(activityItemId, activityId) {
  if (!confirm("Are you sure you want to delete this Activity Item?")) return;

  fetch(`${apiItemUrl}/${encodeURIComponent(activityItemId)}`, { method: "DELETE" })
    .then(res => {
      if (!res.ok) throw new Error("Failed to delete Activity Item");
      alert("Activity Item deleted successfully");
      loadActivityItems(activityId);
    })
    .catch(err => {
      console.error("Error deleting Activity Item:", err);
      alert("Failed to delete Activity Item");
    });
}

searchActivityInput.addEventListener("input", function () {
  loadActivityList(this.value.trim());
});

document.getElementById("btnSearchActivity").addEventListener("click", openActivityModal);
document.getElementById("btnCloseActivityLov").addEventListener("click", closeActivityModal);
document.getElementById("btnSaveActivityItem").addEventListener("click", saveActivityItem);
document.getElementById("btnAddActivityItem").addEventListener("click", () => {
  document.getElementById("activityItemModal").classList.remove("hidden");
});
document.getElementById("btnCancelAddItem").addEventListener("click", () => {
  document.getElementById("activityItemModal").classList.add("hidden");
});
document.getElementById("btnCloseActivityItemModal").addEventListener("click", () => {
  document.getElementById("activityItemModal").classList.add("hidden");
});

Promise.all([
  loadHTML("Navbar", "layouts/navbar.html"),
  loadHTML("Sidebar", "layouts/sidebar.html"),
  loadHTML("Footer", "layouts/footer.html")
]).then(() => {
  const btnSave = document.getElementById("btnSave");
  const btnDelete = document.getElementById("btnDelete");
  const modeInput = document.getElementById("Mode");

  function updateSaveButtonLabel() {
    if (btnSave) btnSave.textContent = modeInput.value === "edit" ? "Update Activity" : "Save Activity";
  }

  if (modeInput) modeInput.addEventListener("change", updateSaveButtonLabel);
  if (btnSave) btnSave.addEventListener("click", saveActivity);
  if (btnDelete) btnDelete.addEventListener("click", deleteActivity);
});

const activityItemSearchInput = document.getElementById("ActivityItemSearch");
if (activityItemSearchInput) {
  activityItemSearchInput.addEventListener("input", function () {
    const activityId = document.getElementById("ActivityId").value.trim();
    if (!activityId) return;
    loadActivityItems(activityId, this.value.trim());
  });
}
