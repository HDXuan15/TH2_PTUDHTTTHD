# HỆ THỐNG QUẢN TRỊ KINH DOANH (QTKD) - PHASE 2 (TUẦN 05)

> 🔗 **Git Repository URL**: [https://github.com/HDXuan15/TH2_PTUDHTTTHD](https://github.com/HDXuan15/TH2_PTUDHTTTHD)  
> 👤 **Sinh viên thực hiện**: [HDXuan15](https://github.com/HDXuan15)  
> 📌 **Bài thực hành**: Phase 2 — Xây dựng hệ thống QTKD (Tuần 05, 06, 07)

Dự án thực hành môn **Phát triển ứng dụng Hệ thống thông tin hiện đại**.
Mã nguồn Tuần 05: Xây dựng nền tảng Web API, Entity Framework Core và kết nối PostgreSQL.

---

## 1. Cấu trúc Solution và Thành phần chính

Dự án được tổ chức theo kiến trúc phân tầng rõ ràng (N-Tier / Clean Architecture), tách biệt giữa tầng Giao diện API, Xử lý nghiệp vụ và Tầng truy cập dữ liệu:

```text
QTKD/
├── src/
│   ├── QTKD.Core/                     # Tầng nghiệp vụ & Mô hình thực thể
│   │   └── Entities/
│   │       ├── Customer.cs            # Thực thể Khách hàng
│   │       ├── Contract.cs            # Thực thể Hợp đồng
│   │       ├── PriceList.cs           # Thực thể Bảng giá
│   │       └── PriceItem.cs           # Thực thể Mục giá / Đơn giá dịch vụ
│   ├── QTKD.Infrastructure/           # Tầng truy cập dữ liệu & EF Core
│   │   ├── Data/
│   │   │   └── QtkdDbContext.cs       # DbContext, cấu hình quan hệ & Seed Data
│   │   └── Migrations/                # Migrations tự động của EF Core
│   └── QTKD.Api/                      # Tầng Web API (ASP.NET Core Web API)
│       ├── Controllers/
│       │   ├── CustomersController.cs # GET /api/customers
│       │   └── ContractsController.cs # GET /api/contracts/{id}
│       ├── appsettings.json           # Cấu hình chuỗi kết nối PostgreSQL mẫu
│       ├── appsettings.Development.json # Cấu hình môi trường dev
│       └── Program.cs                 # Khởi tạo DI, DbContext, Swagger UI
├── docs/
│   ├── specifications.md              # Đặc tả yêu cầu Phase 1 (US03, AC, sơ đồ trạng thái, CTR-01..03)
│   ├── architecture.md                # Sơ đồ và tài liệu mô tả kiến trúc
│   └── database/
│       └── init_database.sql          # Mã nguồn SQL tạo bảng và seed data thuần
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

## 4. Thử nghiệm các Endpoint API

### 1. Endpoint: Lấy danh sách khách hàng
* **Phương thức**: `GET`
* **URL**: `/api/customers`
* **Mẫu gọi curl**:
  ```bash
  curl -X GET "http://localhost:5000/api/customers" -H "accept: application/json"
  ```
* **Kết quả trả về mẫu**:
  ```json
  [
    {
      "id": 1,
      "name": "Công ty Minh Phát",
      "status": "Active"
    },
    {
      "id": 2,
      "name": "Công ty TNHH Hoàng Long",
      "status": "Active"
    }
  ]
  ```

### 2. Endpoint: Lấy chi tiết hợp đồng theo Id
* **Phương thức**: `GET`
* **URL**: `/api/contracts/1`
* **Mẫu gọi curl**:
  ```bash
  curl -X GET "http://localhost:5000/api/contracts/1" -H "accept: application/json"
  ```
* **Kết quả trả về mẫu**:
  ```json
  {
    "id": 1,
    "contractNo": "HD-2026-018",
    "customerId": 1,
    "startDate": "2026-01-01T00:00:00Z",
    "endDate": "2026-12-31T00:00:00Z",
    "status": "Draft",
    "customer": {
      "id": 1,
      "name": "Công ty Minh Phát",
      "status": "Active"
    }
  }
  ```

---

## 5. Minh chứng nộp bài Tuần 05
Theo mục 3.4 của đề bài:
1. **Mã nguồn**: Đã phân tách rõ tầng API (`QTKD.Api`), tầng Domain (`QTKD.Core`), tầng Data (`QTKD.Infrastructure`).
2. **Migration**: Thư mục `src/QTKD.Infrastructure/Migrations` và file script `docs/database/init_database.sql`.
3. **Sơ đồ kiến trúc & Đặc tả yêu cầu**: Chi tiết trong `docs/architecture.md`, `docs/specifications.md` và `README.md`.
4. **Ảnh/Video đối chiếu**: Thực hiện chụp màn hình kết quả gọi API trên Swagger/Postman và xem dữ liệu tương ứng trong bảng PostgreSQL (`SELECT * FROM "Customers";` và `SELECT * FROM "Contracts";`).
