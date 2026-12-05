# HỆ THỐNG QUẢN TRỊ KINH DOANH (QTKD) - PHASE 2 (TUẦN 05 & 06)

> 🔗 **Git Repository URL**: [https://github.com/HDXuan15/TH2_PTUDHTTTHD](https://github.com/HDXuan15/TH2_PTUDHTTTHD)  
> 👤 **Sinh viên thực hiện**: Hình Diễm Xuân - 23127524  
> 📌 **Bài thực hành**: Phase 2 — Xây dựng hệ thống QTKD (Tuần 05, 06, 07)

Dự án thực hành môn **Phát triển ứng dụng Hệ thống thông tin hiện đại**.  
• **Tuần 05**: Xây dựng nền tảng Web API, Entity Framework Core và kết nối PostgreSQL.  
• **Tuần 06**: Lập trình chức năng CRUD Customer, Pricing, Contract và kiểm soát bộ 3 quy tắc nghiệp vụ **CTR-01, CTR-02, CTR-03** cho User Story **US03** (Gửi trình duyệt hợp đồng).

---

## 1. Cấu trúc Solution và Thành phần chính

Dự án được tổ chức theo kiến trúc phân tầng rõ ràng (N-Tier / Clean Architecture), tách biệt giữa tầng Giao diện API, Xử lý nghiệp vụ và Tầng truy cập dữ liệu:

```text
QTKD/
├── src/
│   ├── QTKD.Core/                     # Tầng nghiệp vụ & Mô hình thực thể
│   │   ├── Constants/
│   │   │   └── ContractStatus.cs      # Hằng số trạng thái hợp đồng (Draft, PendingApproval, ...)
│   │   ├── DTOs/                      # Data Transfer Objects cho API Request & Response
│   │   │   ├── CustomerDtos.cs
│   │   │   ├── ContractDtos.cs
│   │   │   └── PriceListDtos.cs
│   │   ├── Entities/                  # Thực thể cơ sở dữ liệu
│   │   │   ├── Customer.cs
│   │   │   ├── Contract.cs
│   │   │   ├── PriceList.cs
│   │   │   └── PriceItem.cs
│   │   └── Services/                  # Interfaces xử lý nghiệp vụ & validation rules
│   │       ├── IContractService.cs
│   │       ├── ICustomerService.cs
│   │       └── IPriceListService.cs
│   ├── QTKD.Infrastructure/           # Tầng truy cập dữ liệu & EF Core
│   │   ├── Data/
│   │   │   └── QtkdDbContext.cs       # DbContext, cấu hình quan hệ & Seed Data
│   │   ├── Migrations/                # Migrations tự động của EF Core
│   │   └── Services/                  # Hiện thực hóa nghiệp vụ & kiểm soát CTR-01, 02, 03
│   │       ├── ContractService.cs
│   │       ├── CustomerService.cs
│   │       └── PriceListService.cs
│   └── QTKD.Api/                      # Tầng Web API (ASP.NET Core Web API)
│       ├── Controllers/
│       │   ├── CustomersController.cs # CRUD Khách hàng
│       │   ├── ContractsController.cs # CRUD Hợp đồng & Gửi duyệt (US03)
│       │   └── PriceListsController.cs# Bảng giá & Mục giá
│       ├── appsettings.json           # Cấu hình chuỗi kết nối mẫu
│       ├── appsettings.Development.json # Cấu hình môi trường dev
│       ├── Program.cs                 # Khởi tạo DI, DbContext, Swagger UI
│       └── QTKD.Api.http              # Kịch bản gọi API kiểm thử tự động
├── docs/
│   ├── specifications.md              # Đặc tả yêu cầu Phase 1 (US03, AC, sơ đồ trạng thái, CTR-01..03)
│   ├── api_week06.md                  # Danh sách API tuần 06, request/response mẫu & bảng đối chiếu code
│   ├── architecture.md                # Sơ đồ và tài liệu mô tả kiến trúc
│   └── database/
│       ├── init_database.sql          # Mã nguồn SQL tạo database và seed data
│       └── update_week06.sql          # Script cập nhật migration tuần 06
├── tests/                             # Thư mục kiểm thử (chuẩn bị cho Tuần 7)
├── QTKD.sln                           # Solution chính
└── README.md
```

### Sơ đồ kiến trúc (Mermaid)

```mermaid
graph TD
    Client["Client / Swagger / Postman"]
    
    subgraph "src/QTKD.Api (Tầng API)"
        CustCtrl["CustomersController"]
        ContCtrl["ContractsController"]
        Swagger["Swagger UI / OpenAPI"]
    end
    
    subgraph "src/QTKD.Core (Tầng Nghiệp vụ & Thực thể)"
        EntCustomer["Entity: Customer"]
        EntContract["Entity: Contract"]
        EntPriceList["Entity: PriceList"]
        EntPriceItem["Entity: PriceItem"]
    end
    
    subgraph "src/QTKD.Infrastructure (Tầng Dữ liệu)"
        DbContext["QtkdDbContext"]
        Migrations["EF Core Migrations"]
    end
    
    Database[("PostgreSQL Database\n(qtkd_db)")]

    Client -->|HTTP GET /api/customers| CustCtrl
    Client -->|HTTP GET /api/contracts/{id}| ContCtrl
    CustCtrl --> DbContext
    ContCtrl --> DbContext
    DbContext --> EntCustomer
    DbContext --> EntContract
    DbContext --> EntPriceList
    DbContext --> EntPriceItem
    DbContext -->|Npgsql / EF Core| Database
```

---

## 2. Mô hình Thực thể & Quan hệ cơ sở dữ liệu

- **Customer** (Khách hàng): `Id` (PK), `Name`, `Status`.
- **Contract** (Hợp đồng): `Id` (PK), `ContractNo`, `CustomerId` (FK -> `Customer.Id`), `StartDate`, `EndDate`, `Status`.
- **PriceList** (Bảng giá): `Id` (PK), `Name`, `EffectiveDate`.
- **PriceItem** (Mục giá dịch vụ): `Id` (PK), `PriceListId` (FK -> `PriceList.Id`), `ServiceCode`, `UnitPrice`.

**Dữ liệu mẫu khởi tạo (Seed Data)**:
- Customer:
  1. `Id: 1` | `Name: "Công ty Minh Phát"` | `Status: "Active"` (Theo luồng ví dụ xuyên suốt đề bài)
  2. `Id: 2` | `Name: "Công ty TNHH Hoàng Long"` | `Status: "Active"`
- Contract:
  - `Id: 1` | `ContractNo: "HD-2026-018"` | `CustomerId: 1` | `Status: "Draft"`
- PriceList & PriceItems:
  - `Id: 1` | `Name: "Bảng giá tiêu chuẩn 2026"`
  - Item 1: `ServiceCode: "SRV-IT-SUPPORT"` | `UnitPrice: 5,000,000 VND`
  - Item 2: `ServiceCode: "SRV-CLOUD-BACKUP"` | `UnitPrice: 3,500,000 VND`

---

## 3. Hướng dẫn Cài đặt & Khởi chạy

### Yêu cầu tiên quyết:
- .NET SDK (khuyến nghị .NET 8, 9 hoặc 10)
- PostgreSQL Server (đang chạy cổng `5432`)
- Công cụ `dotnet-ef` (cài bằng: `dotnet tool install --global dotnet-ef` nếu chưa có)

### Bước 1: Cấu hình chuỗi kết nối PostgreSQL
Mở file `src/QTKD.Api/appsettings.json` (hoặc `appsettings.Development.json`) và điều chỉnh thông tin đăng nhập PostgreSQL của bạn:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=qtkd_db;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
}
```

*Lưu ý bảo mật*: Không commit mật khẩu cơ sở dữ liệu thực lên GitHub. Bạn có thể truyền biến môi trường hoặc chỉnh sửa file cục bộ:
```bash
# Windows PowerShell:
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=qtkd_db;Username=postgres;Password=your_password"
```

### Bước 2: Chạy Migration để tạo Database và nạp dữ liệu mẫu
Từ thư mục gốc của dự án, chạy lệnh:

```bash
dotnet ef database update --project src/QTKD.Infrastructure --startup-project src/QTKD.Api
```

*(Cách khác: Bạn cũng có thể mở file `docs/database/init_database.sql` và thực thi trực tiếp trên pgAdmin / DBeaver / psql).*

### Bước 3: Khởi động Web API
Chạy lệnh:

```bash
dotnet run --project src/QTKD.Api
```

Sau khi ứng dụng khởi chạy thành công:
- Truy cập Swagger UI trực tiếp tại: `https://localhost:5001/` hoặc `http://localhost:5000/`

---

## 4. Kịch bản Thử nghiệm Nghiệp vụ Tuần 06 (US03 & CTR-01, 02, 03)

Hệ thống có file kịch bản chạy thử tự động: `src/QTKD.Api/QTKD.Api.http`. Chi tiết request/response mẫu trong [`docs/api_week06.md`](docs/api_week06.md).

### Luồng Demo tuần tự theo đúng đề bài (Mục 4.3 - Bước 13):
1. **Bước 1: Tạo khách hàng mới** (`POST /api/customers`):
   Tạo khách hàng "Công ty Cổ phần Công nghệ Sao Mai" (Active).
2. **Bước 2: Tạo hợp đồng mới ở Draft** (`POST /api/contracts`):
   Tạo hợp đồng với ngày hiệu lực hợp lệ, trạng thái tự động khởi tạo là `Draft`.
3. **Bước 3: Gửi duyệt khi thiếu file tài liệu bắt buộc (CTR-02)**:
   Gọi `POST /api/contracts/{id}/submit` $\rightarrow$ **Thất bại** (HTTP 400 Bad Request, mã lỗi `CTR-02`). Hợp đồng vẫn giữ nguyên trạng thái `Draft`.
4. **Bước 4: Bổ sung dữ liệu tài liệu đính kèm (CTR-01)**:
   Gọi `PUT /api/contracts/{id}` $\rightarrow$ **Thành công** (Hợp đồng ở Draft được phép sửa theo CTR-01).
5. **Bước 5: Gửi duyệt lại sau khi bổ sung hợp lệ (CTR-02, CTR-03)**:
   Gọi `POST /api/contracts/{id}/submit` $\rightarrow$ **Thành công** (Chuyển sang `PendingApproval`).
6. **Bước 6: Thử sửa hợp đồng khi đang ở PendingApproval (CTR-01)**:
   Gọi `PUT /api/contracts/{id}` $\rightarrow$ **Bị từ chối** (HTTP 400 Bad Request, mã lỗi `CTR-01`). Dữ liệu giữ nguyên.
7. **Bước 7: Thử chuyển thẳng từ Draft sang Approved (CTR-03)**:
   Gọi `PUT /api/contracts/{id}/status?targetStatus=Approved` $\rightarrow$ **Bị từ chối** (HTTP 400 Bad Request, mã lỗi `CTR-03`).
8. **Bước 8: Gửi duyệt lặp lại cùng hợp đồng (Idempotency)**:
   Gọi `POST /api/contracts/{id}/submit` $\rightarrow$ **Bị từ chối** (**HTTP 409 Conflict**, mã lỗi `ALREADY_SUBMITTED`), không tạo thêm xử lý trùng lặp.

---

## 5. Minh chứng nộp bài Tuần 06
Theo mục 4.5 của đề bài:
1. **Mã nguồn**: Cập nhật vào repository của tuần 05, kèm migration bổ sung `AddContractDetails`.
2. **Tài liệu API & Bảng đối chiếu**: Chi tiết trong [`docs/api_week06.md`](docs/api_week06.md) và [`docs/specifications.md`](docs/specifications.md).
3. **Minh chứng Database**: Script SQL khởi tạo hoàn chỉnh [`docs/database/init_database.sql`](docs/database/init_database.sql) và script cập nhật [`docs/database/update_week06.sql`](docs/database/update_week06.sql).
