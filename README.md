# Employee Management System (CRUD with DataGridView)

A Windows Forms desktop application built with **C# (.NET Framework 4.8)** and **SQL Server Express**. Users can register and log in, search employees from a dashboard, and manage employee records (Create, Read, Update, Delete) using a `DataGridView`.

Developed for the OOP2 individual assignment.

## Features

- **Register**: create a new account (duplicate usernames are rejected, passwords must match).
- **Login**: authenticate against the `tbl_users` table with parameterized queries.
- **Dashboard**: search employees by ID or name and view results in a read-only `DataGridView`.
- **Employee management (CRUD)**:
  - **Add** a new employee
  - **Update** an existing employee
  - **Delete** an employee
  - **Clear** the input fields
  - **Search** employees by ID or name
- Input validation with helpful `MessageBox` messages (for example, a gender must be selected).
- Database access uses `System.Data.SqlClient` with parameterized queries and `using` blocks.

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# |
| UI | Windows Forms, `DataGridView` |
| Framework | .NET Framework 4.8 |
| Database | SQL Server Express (`.\SQLEXPRESS`) |
| IDE / Tools | Visual Studio 2022, SQL Server Management Studio (SSMS) |

## Database Schema

Database name: `EmployeeManagementDB`. The full script is in [`database/schema.sql`](database/schema.sql).

**tbl_users**

| Column | Type | Notes |
|---|---|---|
| UserID | INT IDENTITY(1,1) | Primary key |
| Username | NVARCHAR(100) | Required |
| Password | NVARCHAR(100) | Required |

**Emp_details**

| Column | Type | Notes |
|---|---|---|
| EmpId | NVARCHAR(20) | Primary key |
| EmpName | NVARCHAR(100) | Required |
| EmpAge | NVARCHAR(10) | |
| EmpContact | NVARCHAR(20) | |
| EmpGender | NVARCHAR(10) | |

## How to Run

1. Open **SSMS**, connect to your SQL Server Express instance (`.\SQLEXPRESS`) and run `database/schema.sql`.
2. Open `EmployeeDetails/EmployeeDetails/App.config` and check the connection string. If your server name is different, change the `Data Source` value:

   ```xml
   <add name="connString"
        connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=EmployeeManagementDB;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```

3. Open `EmployeeDetails.sln` in Visual Studio and build the solution (`Ctrl+Shift+B`).
4. Press `F5`, register a new account, then log in.

## Application Flow

`frmLogin` -> `frmRegister` (optional) -> `frmLogin` -> `frmDashboard` -> `Form1` (employee CRUD) -> Logout

## Screenshots

| Screen | Preview |
|---|---|
| Login | ![Login](docs/screenshots/01-login.png) |
| Register | ![Register](docs/screenshots/02-register.png) |
| Dashboard | ![Dashboard](docs/screenshots/03-dashboard.png) |
| Dashboard search | ![Dashboard search](docs/screenshots/04-dashboard-search.png) |
| Employee form | ![Employee form](docs/screenshots/05-employee-form.png) |
| Add, update and delete | ![CRUD](docs/screenshots/06-add-update-delete.png) |
| Database tables | ![Database](docs/screenshots/07-database.png) |

## Project Structure

```
.
├── README.md
├── database/
│   └── schema.sql
├── docs/
│   └── screenshots/
├── EmployeeDetails.sln
└── EmployeeDetails/
    ├── App.config
    ├── Program.cs
    ├── Employee.cs
    ├── Form1.cs
    ├── frmLogin.cs
    ├── frmRegister.cs
    └── frmDashboard.cs
```

## Author

- Name: Sabit Uzzaman
- Student ID: 25-63865-3
- Section: P
