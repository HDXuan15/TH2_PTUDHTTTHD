# TÀI LIỆU KIẾN TRÚC HỆ THỐNG QTKD (PHASE 2 - TUẦN 05)

## 1. Giới thiệu tổng quan
Hệ thống Quản trị Kinh doanh (QTKD) được thiết kế theo kiến trúc phân lớp sạch (Clean N-Tier Architecture), nhằm đảm bảo:
- Phân định ranh giới rõ ràng giữa Tầng giao tiếp (Web API), Tầng nghiệp vụ (Domain/Core) và Tầng truy cập dữ liệu (Infrastructure).
- Thuận tiện cho việc mở rộng các quy tắc nghiệp vụ ở Tuần 06 (CTR-01, CTR-02, CTR-03, US03) và viết kiểm thử tự động ở Tuần 07 (xUnit Unit Test & Integration Test).

---

## 2. Mô hình phân tầng (Layering)

```text
[ Client / Front-End / Postman / Swagger UI ]
                     │ (HTTP REST JSON)
                     ▼
┌─────────────────────────────────────────────────────────┐
│                       QTKD.Api                          │
│ - Controllers: CustomersController, ContractsController │
│ - Cấu hình DI, DbContext, Swagger OpenAPI               │
└────────────────────────────┬────────────────────────────┘
                             │
            ┌────────────────┴────────────────┐
            ▼                                 ▼
┌───────────────────────┐         ┌───────────────────────┐
│       QTKD.Core       │         │  QTKD.Infrastructure  │
│ - Thực thể (Entities):│         │ - QtkdDbContext       │
│   + Customer          │◀────────│ - Cấu hình Fluent API │
│   + Contract          │         │ - Migrations & Seeds  │
│   + PriceList         │         │ - Npgsql.EFCore       │
│   + PriceItem         │         └───────────┬───────────┘
└───────────────────────┘                     │
                                              ▼
                                 ┌─────────────────────────┐
                                 │   PostgreSQL Database   │
                                 │       (qtkd_db)         │
                                 └─────────────────────────┘
```

---

## 3. Các thành phần chính của Solution

### 3.1. Project `QTKD.Core`
- **Mục đích**: Là hạt nhân của hệ thống, không phụ thuộc vào framework ngoài (ngoại trừ các thư viện nền tảng C#).
- **Thực thể**:
  - `Customer`: Quản lý thông tin khách hàng (`Id`, `Name`, `Status`).
  - `Contract`: Quản lý hợp đồng (`Id`, `ContractNo`, `CustomerId`, `StartDate`, `EndDate`, `Status`).
  - `PriceList`: Quản lý bảng giá (`Id`, `Name`, `EffectiveDate`).
  - `PriceItem`: Quản lý đơn giá từng dịch vụ (`Id`, `PriceListId`, `ServiceCode`, `UnitPrice`).

### 3.2. Project `QTKD.Infrastructure`
- **Mục đích**: Quản lý truy cập dữ liệu, ánh xạ ORM giữa C# Entity và bảng PostgreSQL.
- **Thành phần**:
  - `QtkdDbContext`: Kế thừa `DbContext` từ Entity Framework Core, ánh xạ các bảng `Customers`, `Contracts`, `PriceLists`, `PriceItems`.
  - Cấu hình quan hệ:
    - `Customer` 1 – N `Contract` (Foreign Key `CustomerId`, `OnDelete: Restrict`).
    - `PriceList` 1 – N `PriceItem` (Foreign Key `PriceListId`, `OnDelete: Cascade`).
  - Migrations: Bộ mã sinh bảng và dữ liệu mẫu tự động (`InitialCreate`).

### 3.3. Project `QTKD.Api`
- **Mục đích**: Điểm đón nhận yêu cầu (HTTP Request) và trả về dữ liệu (HTTP Response).
- **Controllers**:
  - `CustomersController`: `GET /api/customers`
  - `ContractsController`: `GET /api/contracts/{id}`
- **OpenAPI & Swagger**: Cung cấp giao diện trực quan tại root URL (`/`) để sinh viên và giảng viên dễ dàng kiểm thử trực tiếp trên trình duyệt.

---

## 4. Mô hình quan hệ thực thể (ERD)

```mermaid
erDiagram
    CUSTOMERS ||--o{ CONTRACTS : "1 to N"
    PRICELISTS ||--o{ PRICEITEMS : "1 to N"

    CUSTOMERS {
        int Id PK
        string Name
        string Status
    }

    CONTRACTS {
        int Id PK
        string ContractNo
        int CustomerId FK
        datetime StartDate
        datetime EndDate
        string Status
    }

    PRICELISTS {
        int Id PK
        string Name
        datetime EffectiveDate
    }

    PRICEITEMS {
        int Id PK
        int PriceListId FK
        string ServiceCode
        decimal UnitPrice
    }
```
