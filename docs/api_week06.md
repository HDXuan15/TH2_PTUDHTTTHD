# TÀI LIỆU API & BẢNG ĐỐI CHIẾU QUY TẮC NGHIỆP VỤ (TUẦN 06)

---

## 1. Bảng đối chiếu User Story US03 & Bộ quy tắc CTR-01, CTR-02, CTR-03 với mã nguồn

| Mã quy tắc / US | Nội dung yêu cầu | File mã nguồn | Phương thức / Vị trí xử lý | Hành vi và Mã phản hồi |
| :--- | :--- | :--- | :--- | :--- |
| **US03** | Nhân viên kinh doanh gửi hợp đồng lên cấp trên trình duyệt | `ContractService.cs`<br>`ContractsController.cs` | `SubmitContractAsync(int id)`<br>`POST /api/contracts/{id}/submit` | • Kiểm tra toàn bộ điều kiện CTR-02.<br>• Thành công chuyển sang `PendingApproval` (CTR-03).<br>• Trả về HTTP 200 OK. |
| **CTR-01** | Chỉ cho phép sửa hợp đồng khi ở trạng thái `Draft` hoặc `RevisionRequested` | `ContractService.cs`<br>`ContractsController.cs` | `UpdateContractAsync(int id, ...)`<br>`PUT /api/contracts/{id}` | • Nếu `contract.Status != Draft && Status != RevisionRequested`: Từ chối cập nhật.<br>• Trả về **HTTP 400 Bad Request** kèm mã lỗi `CTR-01`. Dữ liệu giữ nguyên. |
| **CTR-02** | Chỉ gửi duyệt khi Customer Active, StartDate < EndDate, nội dung & tệp tài liệu bắt buộc đầy đủ | `ContractService.cs` | `SubmitContractAsync(int id)` (Dòng 122 - 165) | • Kiểm tra Customer Active.<br>• Kiểm tra `StartDate < EndDate`.<br>• Kiểm tra `Description` và `AttachmentUrl` không rỗng.<br>• Thiếu 1 điều kiện $\rightarrow$ Trả về **HTTP 400 Bad Request** kèm mã lỗi `CTR-02`. Trạng thái giữ nguyên `Draft`. |
| **CTR-03** | Tuyệt đối không được chuyển thẳng từ `Draft` sang `Approved` | `ContractService.cs`<br>`ContractsController.cs` | `SubmitContractAsync`<br>`ChangeStatusAsync(int id, ...)`<br>`PUT /api/contracts/{id}/status` | • `Submit` chỉ đổi sang `PendingApproval`.<br>• Cố tình chuyển thẳng `Draft` $\rightarrow$ `Approved` bị từ chối với mã lỗi `CTR-03` (**HTTP 400 Bad Request**). |
| **Idempotency** (Mục 4.3 - Bước 12) | Gửi cùng một hợp đồng nhiều lần không tạo thêm lượt xử lý trùng lặp | `ContractService.cs`<br>`ContractsController.cs` | `SubmitContractAsync` (Dòng 131 - 138) | • Nếu hợp đồng đã ở `PendingApproval`: Từ chối xử lý lặp lại, trả về **HTTP 409 Conflict** kèm mã lỗi `ALREADY_SUBMITTED`, không tạo thêm kết quả trùng. |

---

## 2. Danh sách toàn bộ API Tuần 06 kèm Request / Response mẫu

### 2.1. Phân hệ Khách hàng (`Customers`)

#### 1. Tạo mới khách hàng
* **Endpoint**: `POST /api/customers`
* **Request mẫu (Hợp lệ)**:
  ```json
  {
    "name": "Công ty Cổ phần Công nghệ Sao Mai",
    "status": "Active"
  }
  ```
* **Response mẫu (HTTP 201 Created)**:
  ```json
  {
    "success": true,
    "message": "Tạo khách hàng mới thành công.",
    "data": {
      "id": 3,
      "name": "Công ty Cổ phần Công nghệ Sao Mai",
      "status": "Active"
    }
  }
  ```
* **Request mẫu (Lỗi - Thiếu tên)**:
  ```json
  {
    "name": "",
    "status": "Active"
  }
  ```
* **Response mẫu (HTTP 400 Bad Request)**:
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
    "title": "One or more validation errors occurred.",
    "status": 400,
    "errors": {
      "Name": ["Tên khách hàng là bắt buộc."]
    }
  }
  ```

#### 2. Cập nhật thông tin khách hàng
* **Endpoint**: `PUT /api/customers/{id}`
* **Request mẫu**:
  ```json
  {
    "name": "Công ty Cổ phần Minh Phát (Đã cập nhật)",
    "status": "Active"
  }
  ```
* **Response mẫu (HTTP 200 OK)**:
  ```json
  {
    "success": true,
    "message": "Cập nhật thông tin khách hàng thành công.",
    "data": {
      "id": 1,
      "name": "Công ty Cổ phần Minh Phát (Đã cập nhật)",
      "status": "Active"
    }
  }
  ```

---

### 2.2. Phân hệ Bảng giá (`Pricing`)

#### 1. Tạo bảng giá mới
* **Endpoint**: `POST /api/pricelists`
* **Request mẫu**:
  ```json
  {
    "name": "Bảng giá dịch vụ Cloud 2026",
    "effectiveDate": "2026-06-01T00:00:00Z"
  }
  ```
* **Response mẫu (HTTP 201 Created)**:
  ```json
  {
    "success": true,
    "message": "Tạo bảng giá thành công.",
    "data": {
      "id": 2,
      "name": "Bảng giá dịch vụ Cloud 2026",
      "effectiveDate": "2026-06-01T00:00:00Z",
      "priceItems": []
    }
  }
  ```

#### 2. Thêm mục giá (PriceItem) vào bảng giá
* **Endpoint**: `POST /api/pricelists/{id}/items`
* **Request mẫu (Hợp lệ)**:
  ```json
  {
    "serviceCode": "SRV-SECURITY-AUDIT",
    "unitPrice": 12000000
  }
  ```
* **Response mẫu (HTTP 201 Created)**:
  ```json
  {
    "success": true,
    "message": "Thêm mục giá vào bảng giá thành công.",
    "data": {
      "id": 3,
      "priceListId": 1,
      "serviceCode": "SRV-SECURITY-AUDIT",
      "unitPrice": 12000000
    }
  }
  ```
* **Request mẫu (Lỗi - Đơn giá <= 0)**:
  ```json
  {
    "serviceCode": "SRV-INVALID",
    "unitPrice": 0
  }
  ```
* **Response mẫu (HTTP 400 Bad Request)**:
  ```json
  {
    "success": false,
    "message": "Đơn giá dịch vụ phải lớn hơn 0.",
    "errorCode": "INVALID_PRICE"
  }
  ```

---

### 2.3. Phân hệ Hợp đồng (`Contracts`) & Trình duyệt (US03)

#### 1. Tạo hợp đồng mới
* **Endpoint**: `POST /api/contracts`
* **Request mẫu**:
  ```json
  {
    "contractNo": "HD-2026-099",
    "customerId": 1,
    "startDate": "2026-02-01T00:00:00Z",
    "endDate": "2026-12-31T00:00:00Z",
    "description": "Hợp đồng kiểm thử nghiệp vụ",
    "attachmentUrl": null,
    "totalAmount": 25000000
  }
  ```
* **Response mẫu (HTTP 201 Created - Trạng thái luôn là `Draft`)**:
  ```json
  {
    "success": true,
    "message": "Tạo hợp đồng thành công (trạng thái Draft).",
    "data": {
      "id": 2,
      "contractNo": "HD-2026-099",
      "customerId": 1,
      "customerName": "Công ty Minh Phát",
      "startDate": "2026-02-01T00:00:00Z",
      "endDate": "2026-12-31T00:00:00Z",
      "status": "Draft",
      "description": "Hợp đồng kiểm thử nghiệp vụ",
      "attachmentUrl": null,
      "totalAmount": 25000000
    }
  }
  ```

#### 2. Gửi trình duyệt hợp đồng khi THIẾU TỆP BẮT BUỘC (Quy tắc CTR-02)
* **Endpoint**: `POST /api/contracts/1/submit`
* **Response mẫu (HTTP 400 Bad Request)**:
  ```json
  {
    "success": false,
    "message": "Vi phạm quy tắc CTR-02: Hợp đồng thiếu tệp tài liệu đính kèm bắt buộc (AttachmentUrl không được để trống).",
    "errorCode": "CTR-02",
    "data": null
  }
  ```

#### 3. Cập nhật bổ sung tệp đính kèm khi ở Draft (Quy tắc CTR-01)
* **Endpoint**: `PUT /api/contracts/1`
* **Request mẫu**:
  ```json
  {
    "startDate": "2026-01-01T00:00:00Z",
    "endDate": "2026-12-31T00:00:00Z",
    "description": "Hợp đồng dịch vụ CNTT 2026 đã bổ sung file đính kèm",
    "attachmentUrl": "https://storage.qtkd.vn/contracts/HD-2026-018-signed.pdf",
    "totalAmount": 50000000
  }
  ```
* **Response mẫu (HTTP 200 OK)**:
  ```json
  {
    "success": true,
    "message": "Cập nhật hợp đồng thành công.",
    "data": {
      "id": 1,
      "contractNo": "HD-2026-018",
      "status": "Draft",
      "attachmentUrl": "https://storage.qtkd.vn/contracts/HD-2026-018-signed.pdf"
    }
  }
  ```

#### 4. Gửi trình duyệt lại sau khi bổ sung đủ dữ liệu (Hợp lệ CTR-02, CTR-03)
* **Endpoint**: `POST /api/contracts/1/submit`
* **Response mẫu (HTTP 200 OK - Chuyển sang `PendingApproval`)**:
  ```json
  {
    "success": true,
    "message": "Gửi trình duyệt hợp đồng thành công. Trạng thái đã chuyển sang PendingApproval.",
    "data": {
      "id": 1,
      "contractNo": "HD-2026-018",
      "status": "PendingApproval"
    }
  }
  ```

#### 5. Thử sửa hợp đồng khi đã ở `PendingApproval` (Bị chặn bởi CTR-01)
* **Endpoint**: `PUT /api/contracts/1`
* **Request mẫu**: (Cố tình sửa đổi dữ liệu)
* **Response mẫu (HTTP 400 Bad Request)**:
  ```json
  {
    "success": false,
    "message": "Vi phạm quy tắc CTR-01: Chỉ được phép chỉnh sửa hợp đồng ở trạng thái 'Draft' hoặc 'RevisionRequested'. Trạng thái hiện tại: 'PendingApproval'.",
    "errorCode": "CTR-01",
    "data": null
  }
  ```

#### 6. Thử chuyển trạng thái từ `Draft` sang `Approved` (Bị chặn bởi CTR-03)
* **Endpoint**: `PUT /api/contracts/1/status?targetStatus=Approved`
* **Response mẫu (HTTP 400 Bad Request)**:
  ```json
  {
    "success": false,
    "message": "Vi phạm quy tắc CTR-03: Tuyệt đối không được phép chuyển trạng thái hợp đồng trực tiếp từ 'Draft' sang 'Approved'.",
    "errorCode": "CTR-03",
    "data": null
  }
  ```

---

## 3. Kịch bản Demo tuần tự theo đúng đề bài (Mục 4.3 - Bước 13)

1. **Bước 1**: Gọi `POST /api/customers` $\rightarrow$ Tạo khách hàng mới thành công.
2. **Bước 2**: Gọi `POST /api/contracts` $\rightarrow$ Tạo hợp đồng mới ở trạng thái `Draft` (chưa đính kèm file).
3. **Bước 3**: Gọi `POST /api/contracts/{id}/submit` $\rightarrow$ **Thất bại** (API trả lỗi 400 vi phạm `CTR-02`).
4. **Bước 4**: Gọi `PUT /api/contracts/{id}` $\rightarrow$ Bổ sung `attachmentUrl` và `description` hợp lệ (Thành công theo `CTR-01`).
5. **Bước 5**: Gọi `POST /api/contracts/{id}/submit` $\rightarrow$ **Thành công** (Hợp đồng chuyển sang `PendingApproval` theo `CTR-03`).
6. **Bước 6**: Gọi `SELECT * FROM "Contracts";` trong PostgreSQL để đối chứng trạng thái đã được lưu thành `PendingApproval`.
