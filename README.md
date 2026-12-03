# WP Task 5 — ADO.NET & SQL Server (Windows Forms)

[![.NET](https://img.shields.io/badge/.NET-10.0-purple)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows-blue)](https://www.microsoft.com/windows)
[![Database](https://img.shields.io/badge/Database-SQL%20Server%20Express-red)](https://www.microsoft.com/sql-server/)
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

A progressive lab assignment demonstrating **ADO.NET** fundamentals with **SQL Server** using **Windows Forms (.NET 10)**. The solution contains three projects, each building upon the previous to cover connection management, CRUD operations, and advanced querying with live search and statistics.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Projects](#projects)
- [Database Schema](#database-schema)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Project Details](#project-details)
- [Key Technologies](#key-technologies)
- [Screenshots](#screenshots)
- [License](#license)

---

## 🎯 Overview

This repository contains **Lab 5** for the **Windows Programming I** course. It demonstrates practical ADO.NET usage through three incremental tasks:

| Task | Focus | Key Concepts |
|------|-------|--------------|
| **Task 1** | Create & Connect | `SqlConnection`, connection state, `SqlDataReader`, `DataTable` |
| **Task 2** | Students CRUD | Repository pattern, parameterized queries, `ExecuteScalar`, `ExecuteNonQuery` |
| **Task 3** | Search & Stats | `LIKE` filtering, `ExecuteScalar` for aggregates, `LEFT JOIN`, `ComboBox` from DB |

---

## 🗂 Projects

```
task5.sln
├── Task1_CreateAndConnect/     # Basic connection test + student preview
├── Task2_StudentsCRUD/         # Full CRUD with validation
├── Task3_SearchAndStats/       # Live search, stats, course assignment
└── SchoolDb.sql                # Database setup script
```

All projects:
- Target **.NET 10 (net10.0-windows)**
- Use **Microsoft.Data.SqlClient 6.0.1**
- Built with **Windows Forms** (programmatic UI, no designer drag-drop)
- Follow **Repository pattern** for data access

---

## 🗄 Database Schema

The `SchoolDb.sql` script creates:

### `dbo.Courses`
| Column | Type | Constraints |
|--------|------|-------------|
| Id | INT | PK, IDENTITY(1,1) |
| CourseCode | NVARCHAR(20) | NOT NULL |
| CourseName | NVARCHAR(100) | NOT NULL |

### `dbo.Students`
| Column | Type | Constraints |
|--------|------|-------------|
| Id | INT | PK, IDENTITY(1,1) |
| Name | NVARCHAR(100) | NOT NULL |
| Major | NVARCHAR(100) | NOT NULL |
| Age | INT | NOT NULL, CHECK (Age > 0) |
| CourseId | INT | FK → Courses(Id), NULL allowed |

**Seed Data**: 4 courses + 3 students (see `SchoolDb.sql`)

---

## ✅ Prerequisites

| Requirement | Version |
|-------------|---------|
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | 10.0+ |
| [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) | 2019+ (local instance `.\SQLEXPRESS`) |
| Windows OS | 10/11 |
| Visual Studio 2022 / VS Code / Rider | Latest |

---

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/7efnawi/WP---Task5.git
cd WP---Task5
```

### 2. Set Up the Database
Run the SQL script to create `SchoolDb`, tables, and seed data:

**Using sqlcmd:**
```bash
sqlcmd -S .\SQLEXPRESS -i SchoolDb.sql
```

**Or using SSMS / Azure Data Studio:**
- Open `SchoolDb.sql`
- Connect to `.\SQLEXPRESS`
- Execute (F5)

### 3. Build the Solution
```bash
dotnet build task5.sln
```

### 4. Run Any Task

```bash
# Task 1: Connection Test
dotnet run --project Task1_CreateAndConnect/Task1_CreateAndConnect.csproj

# Task 2: Students CRUD
dotnet run --project Task2_StudentsCRUD/Task2_StudentsCRUD.csproj

# Task 3: Search, Stats & Courses
dotnet run --project Task3_SearchAndStats/Task3_SearchAndStats.csproj
```

> **Note**: All projects use the same connection string:  
> `Server=.\SQLEXPRESS;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True;`

---

## 📖 Project Details

### Task 1 — Create & Connect
**File**: `Task1_CreateAndConnect/Form1.cs`

- Tests `SqlConnection.State` property directly
- Displays connection metadata: `Database`, `DataSource`, `ServerVersion`
- Loads 3 seeded students into a `DataGridView` via `SqlDataReader` → `DataTable`
- Shows success/error message boxes with connection state

**Key Code:**
```csharp
using var conn = new SqlConnection(ConnectionString);
conn.Open();
lblState.Text = $"conn.State: {conn.State}";  // Task requirement
using var cmd = new SqlCommand("SELECT Id, Name, Major, Age FROM dbo.Students", conn);
using var reader = cmd.ExecuteReader();
var table = new DataTable();
table.Load(reader);
dgvPreview.DataSource = table;
```

---

### Task 2 — Students CRUD
**Files**: `Models/Student.cs`, `Data/StudentRepository.cs`, `Form1.cs`

**Repository Methods:**
| Method | SQL Operation | Returns |
|--------|---------------|---------|
| `GetAll()` | `SELECT` | `List<Student>` |
| `Insert()` | `INSERT` + `SCOPE_IDENTITY()` | `int` (new ID) |
| `Update()` | `UPDATE` | `bool` (rows > 0) |
| `Delete()` | `DELETE` | `bool` (rows > 0) |

**UI Features:**
- Input validation with `ErrorProvider`
- Grid selection → populates fields for Edit/Delete
- Confirmation dialog on Delete
- Status label with color-coded feedback

---

### Task 3 — Search, Stats & Courses (Stretch)
**Files**: `Models/Student.cs`, `Models/Course.cs`, `Data/StudentRepository.cs`, `Form1.cs`

**New Repository Methods:**
| Method | SQL Operation | Purpose |
|--------|---------------|---------|
| `Search(keyword)` | `SELECT` + `LIKE` + `LEFT JOIN` | Live filter by Name/Major/Course |
| `GetStudentCount()` | `SELECT COUNT(*)` | Total students (ExecuteScalar) |
| `GetHighestAge()` | `SELECT MAX(Age)` | Oldest student age (ExecuteScalar) |
| `GetCourses()` | `SELECT` from Courses | Populate ComboBox |

**UI Features:**
- **Live search**: `TextChanged` event filters grid instantly
- **Stats panel**: Total students & highest age (auto-refresh on CRUD)
- **Course assignment**: `ComboBox` loaded from `Courses` table via `SqlDataReader`
- **Stretch**: Student model includes `CourseId` + `CourseName` (from JOIN)

**Search Query:**
```sql
SELECT s.Id, s.Name, s.Major, s.Age, s.CourseId,
       ISNULL(c.CourseName, 'Unassigned') AS CourseName
FROM dbo.Students s
LEFT JOIN dbo.Courses c ON s.CourseId = c.Id
WHERE s.Name LIKE @Keyword
   OR s.Major LIKE @Keyword
   OR ISNULL(c.CourseName, '') LIKE @Keyword
ORDER BY s.Id;
```

---

## 🛠 Key Technologies

| Technology | Usage |
|------------|-------|
| **ADO.NET** | Core data access (`SqlConnection`, `SqlCommand`, `SqlDataReader`) |
| **Microsoft.Data.SqlClient** | Modern SQL Server driver (v6.0.1) |
| **Windows Forms** | Desktop UI framework |
| **Repository Pattern** | Separation of data access logic |
| **Parameterized Queries** | SQL injection prevention |
| **ExecuteScalar** | Single-value queries (COUNT, MAX, SCOPE_IDENTITY) |
| **ExecuteReader** | Row-set retrieval |
| **ExecuteNonQuery** | DML operations (INSERT/UPDATE/DELETE) |

---

## 📸 Screenshots

### Task 1 — Create & Connect
![Task 1 — Create & Connect](task1.png)

### Task 2 — Students CRUD
![Task 2 — Students CRUD](task2.png)

### Task 3 — Search & Stats
![Task 3 — Search & Stats](task3.png)

---

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author

**Yousef Mahmoud Hefnawi**  
Windows Programming I — Lab Task 5  
NCT-4

---

⭐ **Star this repo** if you found it helpful for learning ADO.NET with Windows Forms!