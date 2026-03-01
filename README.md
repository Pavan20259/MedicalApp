# Medical Hospital Management System - Setup Instructions

## Prerequisites
- Visual Studio 2019 or later
- .NET Framework 4.8
- SQL Server LocalDB (comes with Visual Studio)

## Setup Steps

### 1. Install NuGet Packages
Open the solution in Visual Studio and restore NuGet packages:
- Right-click on the solution in Solution Explorer
- Select "Restore NuGet Packages"

OR use Package Manager Console:
```
Update-Package -reinstall
```

### 2. Create Database
Open Package Manager Console and run:
```
Enable-Migrations
Update-Database
```

This will create the database and seed it with:
- Admin user: `admin / Admin@123`
- Patient users: `john.doe / Patient@123`, `jane.smith / Patient@123`
- 10 sample patients
- 5 doctors
- Sample appointments

### 3. Run the Application
- Press F5 or click "Start" in Visual Studio
- The application will open in your default browser

## Login Credentials

### Admin Dashboard
- Username: `admin`
- Password: `Admin@123`
- URL: `/Admin/Dashboard`

### Patient Dashboard
- Username: `john.doe`
- Password: `Patient@123`
- URL: `/Patient/Dashboard`

## Features

### Admin Features
✅ Dashboard with real-time stats (auto-refreshes every 60 seconds)
✅ Patient management (CRUD operations with server-side pagination)
✅ Doctor management
✅ Appointment management with status updates
✅ Search and filter patients
✅ AJAX partial page refresh (no full page reload)

### Patient Features
✅ Personal dashboard with appointment stats
✅ Book new appointments
✅ View appointment history
✅ View medical history
✅ Tab-based navigation with AJAX loading

## Technology Stack
- **Backend**: ASP.NET MVC 5 (.NET Framework 4.8)
- **Database**: SQL Server LocalDB
- **ORM**: Entity Framework 6 (Code First)
- **Authentication**: JWT (stored in HttpOnly cookies)
- **UI**: Bootstrap 4, jQuery, Font Awesome
- **Logging**: NLog
- **DI**: Unity IoC Container

## Database Tables
- Users
- Patients
- Doctors
- Appointments
- MedicalRecords
- AuditLogs
- AppLogs

## Project Structure
```
MedicalApp/
├── Areas/
│   ├── Admin/           # Admin dashboard
│   └── Patient/         # Patient portal
├── Controllers/         # Main controllers
├── Models/
│   ├── Domain/         # EF entities
│   └── ViewModels/     # View models
├── Services/           # Business logic
├── Repositories/       # Data access
├── Filters/           # Custom attributes
├── Helpers/           # Utility classes
└── Views/             # Razor views
```

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server LocalDB is installed
- Check connection string in Web.config
- Run `Update-Database` again

### Package Restore Issues
- Clear NuGet cache: `nuget.exe locals all -clear`
- Restore packages: Right-click solution → Restore NuGet Packages

### Build Errors
- Clean solution: Build → Clean Solution
- Rebuild: Build → Rebuild Solution

## Notes
- The application uses JWT authentication stored in HttpOnly cookies
- Dashboard stats auto-refresh every 60 seconds without page reload
- Patient list supports server-side pagination for handling large datasets
- All passwords are hashed using SHA256
