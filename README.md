# Restaurant ERP System (C# WinForms + TXT Database)

A professional, beginner-friendly **Restaurant ERP** application built with **C# (.NET 8, Windows Forms)** using **`.txt` files** for storage (no SQL/MySQL/SQLite/EF).

This project is ideal for:
- academic submissions
- file-handling/OOP practice
- small desktop ERP prototype workflows

---

## Features

### Authentication
- Role-based login from `Data/users.txt`
- Roles: **Admin**, **Cashier**, **Kitchen**

### Admin Modules
- Menu Management (CRUD + search)
- Inventory Management (CRUD + low-stock view)
- Supplier Management (CRUD)
- Employee Management (CRUD)
- Reports (orders, revenue, menu count, low stock)

### Cashier Modules
- Create orders with multiple menu items
- Auto-calculate order total
- Generate bill from selected order
- Download bill as `.txt`
- View all orders

### Kitchen Modules
- View active kitchen orders
- Update order status with forward-only flow:
  - `Pending -> Preparing -> Completed`
  - `Pending/Preparing -> Cancelled`

### Dashboard UI
- Professional modern sidebar dashboard
- Role-specific widgets and quick actions
- Sales overview chart (last 7 days)
- Low-stock alert panel

---

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8 (`net8.0-windows`)
- **UI:** Windows Forms
- **Data Storage:** Plain text files (`.txt`)
- **Architecture:** OOP with Models, Services, Helpers, Forms

---

## Project Structure

```text
RestaurantERP/
├── Data/
│   ├── users.txt
│   ├── menu.txt
│   ├── orders.txt
│   ├── bills.txt
│   ├── inventory.txt
│   ├── suppliers.txt
│   └── employees.txt
├── Forms/
│   ├── LoginForm.cs
│   ├── AdminDashboardForm.cs
│   ├── CashierDashboardForm.cs
│   ├── KitchenDashboardForm.cs
│   ├── MenuManagementForm.cs
│   ├── InventoryManagementForm.cs
│   ├── SupplierManagementForm.cs
│   ├── EmployeeManagementForm.cs
│   ├── OrderManagementForm.cs
│   ├── BillingForm.cs
│   ├── KitchenOrderForm.cs
│   └── ReportsForm.cs
├── Helpers/
│   ├── FileHandler.cs
│   ├── AppServices.cs
│   ├── UiHelper.cs
│   ├── DashboardHelper.cs
│   └── ManagementFormLayout.cs
├── Models/
├── Services/
├── Program.cs
└── RestaurantERP.csproj
```

---

## Getting Started

### Prerequisites

- Windows OS
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

Verify:

```powershell
dotnet --version
```

### Run

```powershell
cd C:\Users\Thidas\Documents\GitHub\Restaurant-ERP
dotnet run
```

---

## Demo Login Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `admin123` |
| Cashier | `cashier` | `cash123` |
| Kitchen | `kitchen` | `kitchen123` |

---

## Data Format (TXT)

Files use pipe-separated values (`|`) for simple file CRUD.

Example from `menu.txt`:

```text
M001|Veg Burger|Fast Food|120|True
```

---

## Bill Download Feature

From **Cashier -> Generate Bill**:
1. Select an order
2. Click **Generate Bill**
3. Click **Download Bill**
4. Save `.txt` bill anywhere on your system

---

## Academic/OOP Notes

This project clearly demonstrates:
- class-based modeling (`User`, `MenuItem`, `Order`, `Bill`, etc.)
- service layer separation
- reusable helper utilities
- file handling CRUD with validation and exception handling

---

## Future Improvements

- Add chart library for richer graphs
- Add profile/settings persistence
- Add printable PDF bill export
- Add role-specific activity logs

---

## License

This project is for educational and portfolio use.  
You can adapt it for your own learning/project needs.

