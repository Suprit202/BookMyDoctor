# 🏥 BookMyDoctor Platform

An enterprise-grade, N-Tier ASP.NET Core MVC application designed for managing hospital networks, doctor schedules, and patient appointments.

## 🛠 Tech Stack
* **Framework:** .NET Core 10.0 (ASP.NET Core MVC)
* **Architecture:** N-Tier (Controllers [UI Layer], Services [Business Layer], Repositories[Data Access Layer], Utility [Common Layer])
* **Database:** SQL Server & Entity Framework Core (DB-First)
* **Frontend:** Tailwind CSS, Bootstrap Icons
* **Security:** Custom Role-Based Authentication via Encrypted Cookies

---

## 🚀 Getting Started: Database Setup

This project uses the **Entity Framework Core Database-First Approach**. Since the database schema dictates our C# models, follow these steps to generate your local database before running the application.

**1. Create the Database (Execute SQL Script)**
Build the schema in SQL Server before running the app. The complete generation script is included inside root folder.
1. Open SQL Server Management Studio (SSMS).
2. Connect to your local SQL Server instance (e.g., `(localdb)\mssqllocaldb` or `localhost`).
3. In the repository, navigate to the `DatabaseScripts` folder located at the root of the solution.
4. Open the SQL script (e.g., `BookMyDoctorDB.sql`) inside SSMS.
5. Click **Execute** to generate the `BookMyDoctorDB` database, tables, lookups, and relationships.

**2. Update the Connection String**
Open `BookMyDoctor/appsettings.json` and ensure your `DBConnection` points to the SQL Server instance where you just executed the script.
```json
"ConnectionStrings": {
  "DBConnection": "Server=(localdb)\\mssqllocaldb;Database=BookMyDoctorDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

---

## 🚀 Getting Started: File logger setup

This application utilizes a custom file logger to track errors and system events. By default, it writes to your C:\ drive.

**1. Update file path**
update the LogFilePath in appsettings.json to a directory of your choice
```json
"AppSettings": {
  "LogFilePath": "C:\\BookMyDoctorLogs\\errors.txt"
}
```

## 🚀 Getting Started: Local DNS Configuration (Custom Domain)

To properly simulate a production environment and handle routing, this application runs on a custom local domain: www.bookmydoctor.com.

**1. Set local DNS**
update the LogFilePath in appsettings.json to a directory of your choice

1. Open Notepad as an Administrator.
2. Navigate to: C:\Windows\System32\drivers\etc\ (Change file filter to "All Files (.)").
3. In the repository, navigate to the `DatabaseScripts` folder located at the root of the solution.
4. Open the hosts file and add this line to the very bottom:

```text
127.0.0.1       [www.bookmydoctor.com](https://www.bookmydoctor.com)
```
5. Save and close.
6. Configure lunchSetting.json
```json
    "BookMyDoctor": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://www.bookmydoctor.com:7080;http://www.bookmydoctor.com:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
```

## 🚀 Getting Started: Initialization

Once the application is running on your custom domain, populate the database with test data.

**1. Trigger the Seed Script**
Navigate to the hidden admin endpoint in your browser:
```text
https://www.bookmydoctor.com/Admin/Initialize
```
---

## Features to Explore
* **Admin Dashboard:(Pending)** Manage doctors, view hospital mappings, and monitor system-wide appointment statistics.
* **Doctor Dashboard:** Manage daily availability, approve/cancel appointments, Summary of booking month/year wise, PDF viwe facility and request leave.
* **Patient Portal:** Browse doctors by specialization/hospital/departmernt/name, view real-time slot availability, book appointments, appointment slip, check you own appoinrments via appointment code/registered email.

## Test Credentials

| Role | Full Name | Email | Password |
| :--- | :--- | :--- | :--- |
| **System Admin** | System Admin | `admin@bookmydoctor.com` | `Password@123` |
| **Doctor** | Dr. John Smith | `smith@bookmydoctor.com` | `Password@123` |
| **Doctor** | Dr. Sarah Adams | `adams@bookmydoctor.com` | `Password@123` |
| **Doctor** | Dr. Emily Chen | `chen@bookmydoctor.com` | `Password@123` |
| **Doctor** | Dr. Michael Brown | `brown@bookmydoctor.com` | `Password@123` |
| **Doctor** | Dr. Lisa Ray | `ray@bookmydoctor.com` | `Password@123` |

## 🔗Live link 
**Check out my portfolio:** [View my other projects here](http://bookmyappointment.runasp.net/)
