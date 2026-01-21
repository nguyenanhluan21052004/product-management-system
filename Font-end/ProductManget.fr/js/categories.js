let categoryPage = 1;
let editingCategoryId = null;

/* ================= LOAD CATEGORIES ================= */
async function loadCategories(page = 1) {
    categoryPage = page;
    setActiveTab("category");

    const data = await fetchApi(`${API_BASE}/categories?page=${page}&pageSize=5`);
    if (!data) return;

    let html = `
    <div class="card">
        <div class="card-header d-flex justify-content-between align-items-center">
            <h5 class="mb-0">Danh mục loại sản phẩm</h5>
            <button class="btn btn-success btn-sm" onclick="openCategoryModal()">+ Thêm loại</button>
        </div>
        <div class="card-body">
            <table class="table table-bordered align-middle">
                <thead class="table-light">
                    <tr>
                        <th width="80">ID</th>
                        <th>Tên</th>
                        <th width="160">Hành động</th>
                    </tr>
                </thead>
                <tbody>`;

    data.duLieu
        .sort((a, b) => a.id - b.id) // ✔ sort ID tăng dần
        .forEach(c => {
            html += `
            <tr>
                <td>#${c.id}</td>
                <td>${c.name}</td>
                <td>
                    <button class="btn btn-warning btn-sm me-1"
                        onclick="editCategory(${c.id})">Sửa</button>
                    <button class="btn btn-danger btn-sm"
                        onclick="deleteCategory(${c.id})">Xóa</button>
                </td>
            </tr>`;
        });

    html += `
                </tbody>
            </table>

            <div class="d-flex justify-content-center align-items-center gap-3">
                <button class="btn btn-secondary btn-sm"
                    onclick="loadCategories(${page - 1})"
                    ${page === 1 ? "disabled" : ""}>Trước</button>

                <span>Trang ${data.trangHienTai} / ${data.tongSoTrang}</span>

                <button class="btn btn-secondary btn-sm"
                    onclick="loadCategories(${page + 1})"
                    ${page === data.tongSoTrang ? "disabled" : ""}>Sau</button>
            </div>
        </div>
    </div>`;

    document.getElementById("content").innerHTML = html;
}

/* ================= OPEN MODAL ================= */
function openCategoryModal() {
    editingCategoryId = null;
    document.getElementById("categoryName").value = "";
    document.getElementById("categoryDesc").value = "";
    new bootstrap.Modal(document.getElementById("categoryModal")).show();
}

/* ================= SAVE (ADD / UPDATE) ================= */
async function saveCategory() {
    const name = document.getElementById("categoryName").value.trim();
    const description = document.getElementById("categoryDesc").value.trim();

    if (!name) {
        Swal.fire("Thiếu dữ liệu", "Tên loại không được để trống", "warning");
        return;
    }

    const payload = { name, description };
    const method = editingCategoryId ? "PUT" : "POST";
    const url = editingCategoryId
        ? `${API_BASE}/categories/${editingCategoryId}`
        : `${API_BASE}/categories`;

    try {
        const res = await fetch(url, {
            method,
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload)
        });

        const text = await res.text();

        if (!res.ok) {
            Swal.fire("Lỗi", text, "error");
            return;
        }

        bootstrap.Modal.getInstance(document.getElementById("categoryModal")).hide();
        Swal.fire("Thành công", "Lưu loại sản phẩm thành công", "success");
        loadCategories(categoryPage);

    } catch {
        Swal.fire("Lỗi", "Không kết nối được server", "error");
    }
}

/* ================= DELETE ================= */
async function deleteCategory(id) {
    const confirm = await Swal.fire({
        title: "Xác nhận xóa?",
        text: "Không thể xóa nếu loại đang có sản phẩm",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Xóa",
        cancelButtonText: "Hủy"
    });

    if (!confirm.isConfirmed) return;

    try {
        const res = await fetch(`${API_BASE}/categories/${id}`, {
            method: "DELETE"
        });

        const text = await res.text();

        if (!res.ok) {
            Swal.fire("Không thể xóa", text, "error");
            return;
        }

        Swal.fire("Thành công", "Đã xóa loại sản phẩm", "success");
        loadCategories(categoryPage);

    } catch {
        Swal.fire("Lỗi", "Không kết nối được server", "error");
    }
}

/* ================= EDIT ================= */
async function editCategory(id) {
    try {
        const res = await fetch(`${API_BASE}/categories/${id}`);
        const data = await res.json();

        if (!res.ok) {
            Swal.fire("Lỗi", data.message || "Không tải được dữ liệu", "error");
            return;
        }

        editingCategoryId = id;
        document.getElementById("categoryName").value = data.name;
        document.getElementById("categoryDesc").value = data.description || "";

        new bootstrap.Modal(document.getElementById("categoryModal")).show();

    } catch {
        Swal.fire("Lỗi", "Không kết nối được server", "error");
    }
}
