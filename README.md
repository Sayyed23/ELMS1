<div align="center">
  <h1>Leave Management System</h1>
  <p>A robust and scalable .NET Core web application for managing employee leave requests, allocations, and organizational workflows.</p>

  <!-- Badges -->
  <img src="https://img.shields.io/badge/.NET%20Core-5.0+-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Core" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/Entity%20Framework-Core-0078D4?style=for-the-badge&logo=.net&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white" alt="Bootstrap" />
</div>

<br />

## 📖 Overview
In many companies, Employee Leave Management systems can sometimes be taken into account retrospectively. Some use a paper-based system. Others mark the day in their calendars if they do so at all. This practice grows many issues, especially when asked from the employee’s point of view.

This system digitizes and streamlines this process. It provides the following core features:
- **Instant Application:** Ability to apply for leave at any time of the day.
- **Leave Balances:** Employees can easily view how many leave days they have remaining.
- **Real-time Status:** Track whether a leave application was accepted or rejected.
- **Admin Dashboard:** Admins can monitor how many leaves have been applied for organization-wide.
- **Bulk Allocation:** The ability for the admin to allocate leaves for all employees at once.
- **Individual Adjustments:** The admin can dynamically change the amount of leave for specific employees.

---

## 🏗️ Technical Architecture & Design Patterns
When developing this application, several industry-standard best practices and patterns were employed:

- **Data Access:** Entity Framework Core for robust ORM database connectivity.
- **Design Patterns:** Repository Pattern & Unit Of Work Pattern combined with Dependency Injection for modular, testable code.
- **Architecture:** Model-View-Controller (MVC) Pattern.
- **Security:** ASP.NET Core Identity for secure user authentication, hashing, and authorization.
- **Data Transfer:** Data Transfer Objects (ViewModels) paired with AutoMapper for clean object mapping.
- **UI/UX:** Bootstrap applied to ensure a responsive, clean, and intuitive layout.

### 🗄️ Database Design
<details>
<summary><b>Click to view Entity–Relationship Diagram</b></summary>
<br>
<img src="https://user-images.githubusercontent.com/39452187/125213694-fe275e80-e2d0-11eb-8360-4352812eb95d.JPG" alt="ER diagram">
</details>

<details>
<summary><b>Click to view Database Diagram</b></summary>
<br>
<img src="https://user-images.githubusercontent.com/39452187/125213706-0a132080-e2d1-11eb-9753-331d23a47df0.png" alt="Database diagram">
</details>

---

## 🚀 Getting Started

Follow these steps to set up the project on your local machine.

### Prerequisites
- [.NET Core SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2019/2022 (recommended) or VS Code
- SQL Server (Express or standard edition)

### Installation & Setup
1. **Clone the repository**
   ```bash
   git clone <your-repository-url>
   ```
2. **Open the project** in Visual Studio by double-clicking `Employee Leave Managent.sln`.
3. **Configure Database Connection**
   Open `appsettings.json` within the `Employee Leave Managent` project directory and ensure the `DefaultConnection` string points to your preferred local SQL Server database instance.
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=ELMS1;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```
4. **Apply Entity Framework Migrations**
   Open the **Package Manager Console** in Visual Studio (Tools > NuGet Package Manager > Package Manager Console) and run:
   ```powershell
   Update-Database
   ```
5. **Run the Application**
   Press `F5` or click the "Run" button in Visual Studio.
   *Note: Upon successful first launch, the application will automatically run the SeedData function to create the default Admin User and initial roles.*

### Default Credentials
To access the administrative features immediately after setup, use the seeded admin credentials:
- **Username:** `admin@localhost.com`
- **Password:** `Password1234!`

---

## 📸 Previews & Walkthroughs

### 👔 Admin View
The administrative dashboard allows for comprehensive oversight, leave request approvals/rejections, and leave type management.

![Admin View](https://user-images.githubusercontent.com/39452187/126055054-d4e7598a-6a9a-4377-a82e-5cfa725c111f.gif)

### 🧑‍💻 Employee View
The employee portal provides a simplified interface for requesting leave and viewing available allocations.

![Employee View](https://user-images.githubusercontent.com/39452187/126055062-255e3c29-a987-43c7-b3c5-638a2946f0e4.gif)

---

## 📦 Key NuGet Packages
The project leverages the following major packages to deliver its functionality:
- `AutoMapper` & `AutoMapper.Extensions.Microsoft.DependencyInjection`
- `Microsoft.EntityFrameworkCore.SqlServer` & `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` & `Microsoft.AspNetCore.Identity.UI`
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore`
- `Microsoft.VisualStudio.Web.CodeGeneration.Design`

---

<div align="center">
  <p>Built with ❤️ using .NET Core and MVC</p>
</div>
