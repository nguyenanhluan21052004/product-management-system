let productPage = 1;
let editingProductId = null;

async function loadProducts(page = 1) {
    productPage = page;
    setActiveTab("product");

    const data = await fetchApi(`${API_BASE}/products?page=${page}&pageSize=5`);
    if (!data) return;

    let html = `
    <div class="card">
        <div class="card-header d-flex justify-content-between">
            <h5>Danh sách sản phẩm</h5>
            <button class="btn btn-primary btn-sm" onclick="openProductModal()">+ Thêm sản phẩm</button>
        </div>
        <div class="card-body">
            <table class="table table-bordered">
                <thead>
                    <tr>
                        <th>ID</th><th>Tên</th><th>Loại</th><th>Giá</th><th>Hành động</th>
                    </tr>
                </thead>
                <tbody>`;

    data.duLieu.forEach(p => {
        html += `
        <tr>
            <td>#${p.id}</td>
            <td>${p.name}</td>
            <td>${p.categoryName}</td>
            <td>${p.price.toLocaleString()} đ</td>
            <td>
                <button class="btn btn-warning btn-sm" onclick="editProduct(${p.id})">Sửa</button>
                <button class="btn btn-danger btn-sm" onclick="deleteProduct(${p.id})">Xóa</button>
            </td>
        </tr>`;
    });

    html += `
                </tbody>
            </table>

            <div class="d-flex justify-content-center gap-3">
                <button class="btn btn-secondary btn-sm"
                    onclick="loadProducts(${page - 1})" ${page === 1 ? "disabled" : ""}>Trước</button>
                <span>Trang ${data.trangHienTai} / ${data.tongSoTrang}</span>
                <button class="btn btn-secondary btn-sm"
                    onclick="loadProducts(${page + 1})" ${page === data.tongSoTrang ? "disabled" : ""}>Sau</button>
            </div>
        </div>
    </div>`;

    document.getElementById("content").innerHTML = html;
}

async function openProductModal() {
    editingProductId = null;
    document.querySelectorAll("#productModal input, #productModal textarea").forEach(i => i.value = "");

    const cats = await fetchApi(`${API_BASE}/categories?page=1&pageSize=100`);
    document.getElementById("productCategory").innerHTML =
        cats.duLieu.map(c => `<option value="${c.id}">${c.name}</option>`).join("");

    new bootstrap.Modal(productModal).show();
}

async function saveProduct() {
    const name = productName.value.trim();
    const price = productPrice.value;
    const quantity = productQuantity.value;

    if (!name || !price || !quantity) {
        Swal.fire("Thiếu dữ liệu", "Vui lòng nhập đầy đủ", "warning");
        return;
    }

    const data = {
        name,
        price: Number(price),
        quantity: Number(quantity),
        categoryId: Number(productCategory.value),
        description: productDesc.value
    };

    const method = editingProductId ? "PUT" : "POST";
    const url = editingProductId
        ? `${API_BASE}/products/${editingProductId}`
        : `${API_BASE}/products`;

    await fetchApi(url, {
        method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });

    bootstrap.Modal.getInstance(productModal).hide();
    Swal.fire("Thành công", "Lưu sản phẩm thành công", "success");
    loadProducts(productPage);
}

async function deleteProduct(id) {
    if (!(await Swal.fire({title:"Xóa?",showCancelButton:true})).isConfirmed) return;
    await fetchApi(`${API_BASE}/products/${id}`, { method: "DELETE" });
    loadProducts(productPage);
}
