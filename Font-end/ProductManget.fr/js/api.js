const API_BASE = "https://localhost:7072/api";

// ================= FETCH API =================
async function fetchApi(url, options = {}) {
    try {
        const res = await fetch(url, options);
        if (!res.ok) throw new Error("API error");
        return await res.json();
    } catch (err) {
        console.error(err);
        Swal.fire("Lỗi", "Không kết nối được API", "error");
        return null;
    }
}

// ================= SET ACTIVE TAB =================
function setActiveTab(type) {
    const tabProduct = document.getElementById("tabProduct");
    const tabCategory = document.getElementById("tabCategory");

    if (!tabProduct || !tabCategory) return;

    tabProduct.classList.remove("active");
    tabCategory.classList.remove("active");

    if (type === "product") {
        tabProduct.classList.add("active");
    } else if (type === "category") {
        tabCategory.classList.add("active");
    }
}
