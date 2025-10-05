# 🏢 Asset Management System

A comprehensive web-based Asset Management System built with ASP.NET Core 8.0 and Blazor Server for efficient tracking and management of organizational assets, employees, and assignments.

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Blazor](https://img.shields.io/badge/Blazor-Server-purple)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.0-blue)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-red)

## 🚀 Overview
This professional-grade Asset Management System helps organizations efficiently track and manage their assets, employees, and asset assignments through a modern, responsive web interface.

## Technology Stack
- **Frontend/Backend**: ASP.NET Blazor Server (.NET 8.0)
- **ORM**: Entity Framework Core 8.0
- **Micro ORM**: Dapper (for high-performance reporting queries)
- **Database**: Microsoft SQL Server (LocalDB for development)
- **Authentication**: ASP.NET Identity
- **UI Framework**: Bootstrap 5
- **Excel Export**: ClosedXML

## Features

### 🔐 Authentication
- Secure single-user authentication system
- Admin login with robust session-based authentication
- Protected access to all application features

### 👥 Employee Management
- Add, edit, delete, and view employees
- Employee profiles with contact information
- Department and designation tracking
- Active/Inactive status management
- Employee search and filtering

### 💼 Asset Management
- Complete asset lifecycle management
- Asset categories: Laptop, Monitor, Peripheral, Furniture, etc.
- Asset conditions: New, Good, Needs Repair, Damaged
- Asset status: Available, Assigned, Under Repair, Retired
- Spare asset identification
- Purchase date and warranty tracking
- Serial number and specifications tracking

### 💻 Asset Assignment System
- Assign available assets to active employees
- Track asset assignment history
- Asset return functionality
- Assignment notes and documentation
- Real-time status updates

### 📊 Dashboard & Analytics
- Real-time asset inventory overview
- Asset distribution by type
- Status-based asset counts
- Recent assignments tracking
- Warranty expiry alerts
- Visual cards and charts

### 📈 Reports & Export
- Asset inventory reports
- Assignment history reports
- Warranty expiry reports
- Excel export functionality
- Detailed asset specifications

## Database Schema

### Core Tables
- **Assets**: Asset information and specifications
- **Employees**: Employee profiles and contact details
- **AssetAssignments**: Assignment history and tracking
- **AspNetUsers**: Authentication and user management (Identity)

### Key Relationships
- Asset ↔ AssetAssignments (One-to-Many)
- Employee ↔ AssetAssignments (One-to-Many)
- Proper foreign key constraints with restricted deletion

## Admin Credentials
- **Email**: admin@assetmanagement.com
- **Password**: Admin123!

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or Visual Studio Code
- SQL Server or SQL Server LocalDB

### Installation Steps
1. Clone the repository
2. Navigate to the project directory
3. Restore NuGet packages: `dotnet restore`
4. Update connection string in `appsettings.json` if needed
5. Build the project: `dotnet build`
6. Run the application: `dotnet run`
7. Access the application at: `http://localhost:5024`

### Database Setup
The application uses Entity Framework Core with Code-First migrations. The database and sample data are automatically created on first run.

**Sample Data Included:**
- 4 employees (3 active, 1 inactive)
- 5 assets (various types and statuses)
- 2 asset assignments (1 active, 1 returned)
- Admin user account

## Architecture

### Layered Architecture
- **Presentation Layer**: Blazor Server components and pages
- **Business Logic Layer**: Service classes with business rules
- **Data Access Layer**: Entity Framework Core and Dapper

### Key Services
- `IAssetService`: Asset CRUD operations and business logic
- `IEmployeeService`: Employee management operations
- `IDashboardService`: Dashboard data aggregation (uses Dapper)
- `IReportService`: Report generation and Excel export

### Design Patterns
- Repository pattern implementation through services
- Dependency injection for service resolution
- Entity-based data modeling
- Component-based UI architecture

## Key Features Highlights

### Performance Optimization
- Utilizes Dapper for high-performance read operations (dashboard and reports)
- Leverages Entity Framework for reliable transactional operations
- Implements efficient pagination and filtering mechanisms
- Features optimized database queries with proper indexing strategies

### User Experience
- Responsive design optimized for desktop and tablet usage
- Interactive dashboard featuring real-time data visualization
- Advanced search and filtering capabilities for efficient data management
- Intuitive navigation system with comprehensive breadcrumbs
- User-friendly modal dialogs for quick actions and confirmations

### Data Integrity
- Comprehensive input validation on both client and server sides
- Robust foreign key constraints maintaining referential integrity
- Strict business rule enforcement throughout the application
- Complete audit trails for all assignment transactions
- Graceful error handling with clear, actionable user feedback

## Future Enhancements
- Multi-user support with role-based access
- Asset photo uploads
- Barcode/QR code scanning
- Email notifications for warranty expiry
- Mobile application
- REST API for third-party integrations
- Advanced reporting with charts and graphs

## Support
For technical support or questions about the application, please refer to the source code documentation or contact me at bhavikagianey@gmail.com .

---
**Asset Management System v1.0**  
Built with ❤️ using ASP.NET Blazor Server
