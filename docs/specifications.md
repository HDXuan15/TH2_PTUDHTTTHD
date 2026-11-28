# TÀI LIỆU ĐẶC TẢ YÊU CẦU VÀ THIẾT KẾ HỆ THỐNG QTKD
**Môn học**: Phát triển ứng dụng Hệ thống thông tin hiện đại  
**Giai đoạn**: Phase 2 — Xây dựng hệ thống QTKD (Tuần 05 – Tuần 07)  
**Tài liệu tham chiếu**: Kế thừa kết quả Phase 1 & Hướng dẫn thực hành Phase 2

---

## 1. Bối cảnh & Phạm vi hệ thống

### 1.1. Bối cảnh
Hệ thống Quản trị Kinh doanh (QTKD) hỗ trợ nhân viên kinh doanh quản lý danh mục khách hàng, bảng giá dịch vụ và toàn bộ vòng đời của hợp đồng dịch vụ từ khi khởi tạo nháp đến khi gửi trình duyệt phê duyệt.

### 1.2. Phạm vi thực hiện Phase 2
- **Phạm vi bắt buộc**:
  - Quản lý Khách hàng (`Customer`).
  - Quản lý Bảng giá & Đơn giá dịch vụ (`PriceList`, `PriceItem`).
  - Quản lý Hợp đồng (`Contract`) và thao tác gửi trình duyệt hợp đồng (**US03**).
  - Kiểm soát các quy tắc nghiệp vụ: **CTR-01**, **CTR-02**, **CTR-03**.
  - Kiểm thử tự động xUnit (TC01 – TC08).
- **Phạm vi chưa yêu cầu ở giai đoạn này**: Xây dựng đầy đủ quy trình Phê duyệt (Approval), Thanh toán (Payment), Ký điện tử và giao diện web người dùng cuối (Frontend).

---

## 2. Đặc tả Nghiệp vụ: User Story US03 & Tiêu chí chấp nhận (AC)

### 2.1. User Story US03
> **Là**: Một Nhân viên Kinh doanh (Sales Representative),  
> **Tôi muốn**: Lập hợp đồng mới từ thông tin khách hàng và bảng giá, sau đó gửi hợp đồng lên cấp trên trình duyệt,  
> **Để**: Hợp đồng được thẩm định và phê duyệt chính thức theo đúng quy trình của công ty.

### 2.2. Tiêu chí chấp nhận (Acceptance Criteria - AC)
- **AC01 (Khởi tạo)**: Khi nhân viên kinh doanh tạo hợp đồng mới với khách hàng hợp lệ và khoảng thời gian hợp lệ (`StartDate < EndDate`), hợp đồng phải luôn được tạo ở trạng thái ban đầu là `Draft`.
- **AC02 (Chỉnh sửa)**: Hợp đồng chỉ được phép chỉnh sửa thông tin khi đang ở trạng thái `Draft` hoặc `Revision Requested` (CTR-01).
- **AC03 (Điều kiện gửi duyệt - Preconditions)**: Thao tác gửi duyệt (`submit`) chỉ thành công khi:
  1. Hợp đồng đang ở trạng thái `Draft`.
  2. Khách hàng (`Customer`) được tham chiếu đang tồn tại và ở trạng thái hợp lệ (`Active`).
  3. Thời hạn hợp đồng hợp lệ (`StartDate < EndDate`).
  4. Nội dung và các thông tin bắt buộc đã đầy đủ (CTR-02).
- **AC04 (Hậu điều kiện - Postconditions)**: Khi gửi duyệt thành công, trạng thái hợp đồng chuyển thành `PendingApproval`. Tuyệt đối không được chuyển thẳng sang `Approved` (CTR-03).
- **AC05 (Tính lũy đẳng - Idempotency)**: Nếu gửi duyệt lặp lại cùng một hợp đồng đã ở `PendingApproval`, hệ thống phải từ chối hoặc trả về kết quả tương đương, không tạo ra lượt xử lý trùng lặp.

---

## 3. Các quy tắc nghiệp vụ cốt lõi (Business Rules)

| Mã quy tắc | Ý nghĩa quy tắc | Kiểm tra thực tế | Xử lý vi phạm |
| :--- | :--- | :--- | :--- |
| **CTR-01** | Chỉ cho phép sửa hợp đồng khi ở trạng thái `Draft` hoặc `Revision Requested`. | Thử cập nhật hợp đồng khi trạng thái là `PendingApproval` hoặc `Approved`. | Từ chối cập nhật, trả mã lỗi HTTP 400 Bad Request, giữ nguyên dữ liệu cũ. |
| **CTR-02** | Hợp đồng chỉ được gửi duyệt khi thông tin khách hàng, ngày hiệu lực và các nội dung bắt buộc hợp lệ. | Submit khi thiếu khách hàng, hoặc `StartDate >= EndDate`, hoặc thiếu trường bắt buộc. | Từ chối gửi duyệt, trạng thái vẫn giữ nguyên là `Draft`, trả về thông báo lỗi chi tiết. |
| **CTR-03** | Không được phép chuyển trực tiếp trạng thái hợp đồng từ `Draft` sang `Approved`. | Thử gọi API duyệt hoặc chuyển trạng thái không qua bước trung gian. | Chỉ cho phép chuyển từ `Draft` $\rightarrow$ `PendingApproval`. Trạng thái `Approved` chỉ do quy trình thẩm định quyết định. |

---

## 4. Sơ đồ trạng thái Hợp đồng (Contract State Machine)

```mermaid
stateDiagram-v2
    [*] --> Draft : Tạo hợp đồng mới

    Draft --> PendingApproval : Gửi trình duyệt (Submit hợp lệ theo CTR-02)
    Draft --> Draft : Chỉnh sửa hợp đồng (CTR-01)
    
    PendingApproval --> Approved : Cấp quản lý phê duyệt (Phase sau)
    PendingApproval --> RevisionRequested : Cấp quản lý yêu cầu chỉnh sửa (Phase sau)
    
    RevisionRequested --> PendingApproval : Bổ sung & Gửi duyệt lại
    RevisionRequested --> RevisionRequested : Chỉnh sửa hợp đồng (CTR-01)

    note right of Draft
        CTR-03: Tuyệt đối CẤM chuyển thẳng 
        từ Draft sang Approved
    end note

    note left of PendingApproval
        CTR-01: CẤM chỉnh sửa hợp đồng 
        khi đang ở PendingApproval
    end note
```

---

## 5. Từ điển dữ liệu (Data Dictionary)

### 5.1. Bảng `Customers` (Khách hàng)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `Id` | INTEGER | PK, Auto Increment | Mã định danh duy nhất của khách hàng |
| `Name` | VARCHAR(255) | NOT NULL | Tên công ty / khách hàng |
| `Status` | VARCHAR(50) | NOT NULL | Trạng thái khách hàng (`Active`, `Inactive`) |

### 5.2. Bảng `Contracts` (Hợp đồng)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `Id` | INTEGER | PK, Auto Increment | Mã định danh duy nhất của hợp đồng |
| `ContractNo` | VARCHAR(100) | NOT NULL, UNIQUE | Số hiệu văn bản hợp đồng (VD: `HD-2026-018`) |
| `CustomerId` | INTEGER | NOT NULL, FK | Khóa ngoại tham chiếu đến `Customers(Id)` |
| `StartDate` | TIMESTAMPTZ | NOT NULL | Ngày bắt đầu có hiệu lực |
| `EndDate` | TIMESTAMPTZ | NOT NULL | Ngày kết thúc hiệu lực (`EndDate > StartDate`) |
| `Status` | VARCHAR(50) | NOT NULL | Trạng thái (`Draft`, `PendingApproval`, ...) |

### 5.3. Bảng `PriceLists` (Bảng giá dịch vụ)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `Id` | INTEGER | PK, Auto Increment | Mã định danh bảng giá |
| `Name` | VARCHAR(255) | NOT NULL | Tên bảng giá (VD: Bảng giá tiêu chuẩn 2026) |
| `EffectiveDate` | TIMESTAMPTZ | NOT NULL | Ngày áp dụng bảng giá |

### 5.4. Bảng `PriceItems` (Mục giá dịch vụ chi tiết)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `Id` | INTEGER | PK, Auto Increment | Mã định danh mục giá |
| `PriceListId` | INTEGER | NOT NULL, FK | Khóa ngoại tham chiếu đến `PriceLists(Id)` |
| `ServiceCode` | VARCHAR(100) | NOT NULL | Mã dịch vụ (VD: `SRV-IT-SUPPORT`) |
| `UnitPrice` | NUMERIC(18,2) | NOT NULL | Đơn giá niêm yết (Đơn giá > 0) |

---

## 6. Đặc tả Giao diện API Tuần 05

### 6.1. `GET /api/customers`
* **Mục tiêu**: Lấy toàn bộ danh sách khách hàng để nhân viên kinh doanh chọn khi lập hợp đồng.
* **Mã phản hồi**:
  * `200 OK`: Trả về mảng JSON các đối tượng Customer.

### 6.2. `GET /api/contracts/{id}`
* **Mục tiêu**: Xem chi tiết thông tin một hợp đồng theo mã Id, bao gồm thông tin khách hàng đi kèm.
* **Tham số**: `id` (int, trên đường dẫn URL).
* **Mã phản hồi**:
  * `200 OK`: Trả về đối tượng Contract chi tiết và object `customer`.
  * `404 Not Found`: Không tồn tại hợp đồng với Id cung cấp.
