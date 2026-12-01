<div align="center">

# 🗓️ Employee Attendance & Leave Management System

**Track attendance. Catch late arrivals. Manage leave, all from one clean console app.**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)

`Classes` · `Interfaces` · `Delegates` · `Events` · `Collections`

</div>

---

## 👥 Team

| 👤 Name | 🎓 Roll No. |
|---|---|
| [Member 1] | [Roll No.] |
| [Member 2] | [Roll No.] |
| [Member 3] | [Roll No.] |
| [Member 4] | [Roll No.] |

🏫 **[College / Department]**  ·  👨‍🏫 **Guide:** [Faculty Name]

---

## 🎯 Problem Statement

Small offices still run on paper registers and spreadsheets. 😩

- ⏰ Late arrivals are noticed only at month end
- 🧮 Leave balances are calculated by hand
- 📭 Managers get no instant alert when someone applies for leave

This project automates all of it with a simple, database-backed .NET app. ✅

---

## ✨ Features

| | Feature |
|---|---|
| 🟢 | Check-in / check-out, after **09:30** is marked **Late** |
| 🔒 | One check-in per employee per day (code + DB constraint) |
| 📊 | Attendance history with filters: all, late only, this month |
| 📋 | Today's report: Present / Late / Absent for everyone |
| 🏖️ | Leave application with validation (no past dates, weekends not counted, balance check) |
| 🚦 | First-come-first-served leave approval queue |
| 🔄 | Automatic leave balance update on approval |
| 🔔 | Live notifications on screen + `activity_log.txt` |
| 🗄️ | Database and tables are created automatically on first run |

---

## 🧠 Concepts Covered

| Concept | 🔍 Where it's used |
|---|---|
| 🏗️ **Classes** | `Person` (abstract) → `Employee`; `AttendanceRecord`, `LeaveRequest`, `AttendanceService`, `LeaveService` |
| 🔌 **Interfaces** | `IEmployeeRepository`, `IAttendanceRepository`, `ILeaveRepository`, `INotifier` (→ `ConsoleNotifier`, `FileLogNotifier`) |
| 📨 **Delegates** | Custom `LeaveDecisionHandler`, `Predicate<AttendanceRecord>` filters, `Func<LeaveRequest,bool>` for approve / reject |
| ⚡ **Events** | `AttendanceMarked`, `LeaveApplied`, `LeaveDecided` |
| 📦 **Collections** | `Dictionary` (employee cache), `Queue` (pending leaves), `HashSet` (weekends), `List` (reports) |

---

## 🛠️ Tech Stack

| 🧰 Component | Technology |
|---|---|
| 💻 Language | C# |
| ⚙️ Framework | .NET 8 console app |
| 🔗 Data access | ADO.NET + `Microsoft.Data.SqlClient` |
| 🗄️ Database | SQL Server (LocalDB on Windows, Docker on Mac/Linux) |
| ✏️ Editor | Visual Studio 2022 / VS Code + C# Dev Kit |

---

## 🏛️ Architecture

```mermaid
flowchart TD
    A["🖥️ Presentation<br/>Program.cs (console menu)"] --> B["🧩 Business Logic<br/>AttendanceService · LeaveService"]
    B -->|"⚡ events"| N["🔔 INotifier<br/>Console · File log"]
    B --> C["🔌 Data Access<br/>Repository interfaces + ADO.NET"]
    C --> D[("🗄️ SQL Server<br/>AttendanceDB")]
```

> 💡 Services depend only on **interfaces**, so the database code can be swapped without touching business logic.

---

## 🗃️ Database Design

```mermaid
erDiagram
    Employees ||--o{ Attendance : has
    Employees ||--o{ LeaveRequests : applies
    Employees {
        int EmployeeId PK
        string Name
        string Department
        string Email
        int LeaveBalance
    }
    Attendance {
        int AttendanceId PK
        int EmployeeId FK
        date AttDate
        time CheckIn
        time CheckOut
        string Status
    }
    LeaveRequests {
        int LeaveId PK
        int EmployeeId FK
        date FromDate
        date ToDate
        string Reason
        string Status
    }
```

🔑 `UNIQUE (EmployeeId, AttDate)` blocks a second check-in on the same day.

---

## 📁 Project Structure

```
📦 AttendanceSystem
 ┣ 📜 Program.cs        → console menu, validation, event subscriptions
 ┣ 📜 Models.cs         → classes & enums
 ┣ 📜 Interfaces.cs     → repository interfaces + INotifier
 ┣ 📜 Events.cs         → custom delegate + event args
 ┣ 📜 Notifiers.cs      → ConsoleNotifier, FileLogNotifier
 ┣ 📜 Services.cs       → business logic, events, Queue, Dictionary
 ┣ 📜 Repositories.cs   → ADO.NET data access
 ┣ 📜 Database.cs       → connection + auto schema creation
 ┣ 📜 Database.sql      → optional manual schema
 ┗ 📜 AttendanceSystem.csproj
```

---

## 🚀 Getting Started

**📋 You need:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) + SQL Server (LocalDB or Docker)

### 🪟 Windows
```bash
git clone https://github.com/Akhil7167/AttendanceSystem.git
cd AttendanceSystem
dotnet run
```

### 🍎 Mac / 🐧 Linux
LocalDB is Windows-only, so start SQL Server in Docker first (one time):
```bash
docker run --platform linux/amd64 -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Your_Password123" -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```
Then:
```bash
git clone https://github.com/Akhil7167/AttendanceSystem.git
cd AttendanceSystem
dotnet run
```
🔁 Next time, just run `docker start sqlserver` before `dotnet run`.

> ⚠️ The Docker password lives in `Database.cs` (`DockerPassword`). Change it in both places together, and use demo passwords only.

🎉 First run auto-creates the database, tables and 3 sample employees.

---

## 🎮 How to Use

```
 1. Add Employee            6. Today's Attendance Report
 2. List Employees          7. Apply for Leave
 3. Check-In                8. Approve / Reject Next Leave
 4. Check-Out               9. View Leave History
 5. View Attendance         0. Exit
```

**🎬 Quick demo flow**
1. 👀 **List Employees** (2) to see the sample data
2. ✅ **Check-In** (3), a 🔔 notification appears and the event is logged
3. 📋 **Today's Report** (6) shows Present / Late / Absent
4. 🏖️ **Apply for Leave** (7), dates in `dd-MM-yyyy`
5. 🚦 **Approve / Reject** (8) handles the oldest pending request
6. 📜 **Leave History** (9) shows the final status

---

## 🧪 Test Cases

| # | 🧾 Test case | ✅ Expected result |
|---|---|---|
| 1 | Add employee, valid details | Saved, Id shown |
| 2 | Add employee, empty name | Error: input cannot be empty |
| 3 | Check-in before 09:30 | 🟢 Present |
| 4 | Check-in after 09:30 | 🟠 Late |
| 5 | Second check-in same day | Error: already checked in |
| 6 | Check-in with unknown Id | Error: employee not found |
| 7 | Leave longer than balance | Error: not enough balance |
| 8 | Leave dates in the past | Error: date cannot be in past |
| 9 | Leave only on weekends | Error: all dates are weekends |
| 10 | Manager approves a leave | Approved, balance reduced |

---

## ⚠️ Limitations

- 🖥️ Console interface only, no GUI
- 🔐 No login or role-based access
- 🎉 No public holiday calendar
- 🕤 Fixed office start time (09:30)

## 🔮 Future Scope

- 🪟 Windows Forms or web interface
- 👮 Login with admin / employee roles
- 📧 Email or SMS leave alerts
- 📤 Export reports to Excel / PDF
- 🧬 Biometric or QR-code check-in

---

## 📚 References

- 📘 Microsoft Learn: C# documentation
- 📘 Microsoft Learn: Delegates and Events
- 📘 Microsoft Learn: Collections (`System.Collections.Generic`)
- 📘 Microsoft Learn: ADO.NET and `Microsoft.Data.SqlClient`
- 📘 Microsoft Learn: SQL Server documentation

<div align="center">

⭐ **If this helped you, star the repo!** ⭐

</div>
