
 ---
 Document Management System
 ---
 Overview
 ---
A comprehensive ASP.NET Core MVC web application for managing, tracking, and processing documents with role-based access control, approval workflows, and reporting capabilities.

https://img.shields.io/badge/ASP.NET_Core-8.0-purple
https://img.shields.io/badge/Entity_Framework-8.0-green
https://img.shields.io/badge/Bootstrap-5.3-blue
https://img.shields.io/badge/SQL_Server-2022-red

 Features
 Authentication & Authorization
User Registration & Login with secure password hashing

Role-based access control with 5 predefined roles:

 Admin - Full system access

 Finance - Financial reports and approvals

 Manager - Document approval and management

 Reviewer - Document review capabilities

 Viewer - Read-only access

Persistent sessions with configurable timeout

---
 Document Management
Upload documents with metadata (Invoice #, Vendor, Date, Amount)

Duplicate detection - Automatic identification of duplicate invoices

Document status tracking:

⏳ Pending - Awaiting review

✅ Approved - Successfully processed

❌ Rejected - Requires attention

Search & Filter across all document fields

CRUD Operations - Create, Read, Update, Delete documents

 Approval Workflow
Status management for documents (Pending → Approved/Rejected)

Bulk actions for multiple documents

Audit trail of status changes

Role-based approval permissions

---
 Reporting & Analytics
 ---
Filterable reports by vendor and status

Export capabilities:

PDF Export using QuestPDF

 Excel Export using ClosedXML

Real-time document statistics

Visual status indicators with color-coded badges

---
 System Architecture
 ---
Technology Stack
text
Frontend:    Bootstrap 5.3 + Font Awesome
Backend:     ASP.NET Core MVC 8.0
Database:    SQL Server / LocalDB
ORM:         Entity Framework Core 8.0
PDF Export:  QuestPDF
Excel Export:ClosedXML
Authentication: ASP.NET Core Identity
Project Structure
text
DocumentManagementSystem/
├── Controllers/
│   ├── AccountController.cs      # User authentication
│   ├── DocumentsController.cs    # Document CRUD operations
│   ├── ApprovalController.cs     # Document approval workflow
│   ├── ReportsController.cs      # Reporting and exports
│   └── HomeController.cs         # Dashboard and navigation
├── Models/
│   ├── ApplicationUser.cs        # Extended Identity user
│   ├── Document.cs              # Document entity model
│   ├── ReportViewModel.cs       # Report data model
│   └── AccountModels.cs         # Login/Register models
├── Views/
│   ├── Home/                    # Dashboard views
│   ├── Documents/              # Document management views
│   ├── Approval/               # Approval workflow views
│   ├── Reports/                # Report generation views
│   └── Account/                # Authentication views
├── Services/                   # Business logic services
├── Data/                      # Database context
├── wwwroot/                   # Static files
└── Program.cs                 # Application entry point
🔧 Installation & Setup
Prerequisites
.NET 8.0 SDK

Visual Studio 2022 or VS Code

SQL Server 2022 or SQL Server Express

Step-by-Step Setup
1. Clone the Repository
bash
git clone https://github.com/yourusername/DocumentManagementSystem.git
cd DocumentManagementSystem
2. Configure Database Connection
Edit appsettings.json:

json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DMS_Database;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
3. Apply Database Migrations
bash
dotnet ef database update
Or from Package Manager Console in Visual Studio:

powershell
Update-Database
4. Run the Application
bash
dotnet run


---
 Default User Accounts
 --
The system automatically creates these users on first run:

Email	Password	Role	Permissions
---
admin@docuflowpro.com	Admin@1234	Admin	Full system access
finance@docuflowpro.com	Finance@1234	Finance	Financial reports + approval
user@docuflowpro.com	User@1234	Viewer	Read-only access

---
 User Guide
1. Registration & Login
Navigate to /Account/Register to create a new account

New users are automatically assigned the "Viewer" role

Login at /Account/Login

2. Document Management
Upload Documents
Click "Upload" button on Documents page

Fill in document metadata:

Invoice Number

Vendor Name

Invoice Date

Total Amount

Upload the document file

System automatically checks for duplicates

Manage Documents
View: Click eye icon to see details

Edit: Click edit icon to modify

Delete: Click trash icon to remove

Filter: Use search box for quick filtering

3. Approval Workflow
For Reviewers/Managers/Admins:
Navigate to "Approval Queue" from Home

View documents by status (Pending/Approved/Rejected)

Approve: Click checkmark ✓

Reject: Click X mark ✗

Reset: Click undo to revert to Pending

4. Reports & Export
Generate Reports:
Go to Reports page

Filter by:

Vendor name (partial match)

Document status

View filtered results in table

---
Export Data:
PDF Export: Generates formatted PDF report

Excel Export: Creates downloadable Excel file

 Database Schema
Users Table (AspNetUsers)
sql
CREATE TABLE AspNetUsers (
    Id INT PRIMARY KEY IDENTITY,
    UserName NVARCHAR(256),
    Email NVARCHAR(256),
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    -- Additional Identity fields
)
Documents Table
sql
CREATE TABLE Documents (
    Id INT PRIMARY KEY IDENTITY,
    InvoiceNumber NVARCHAR(100) NOT NULL,
    VendorName NVARCHAR(200) NOT NULL,
    InvoiceDate DATETIME NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL, -- 0=Pending, 1=Approved, 2=Rejected
    FileName NVARCHAR(500),
    FilePath NVARCHAR(1000),
    IsDuplicate BIT DEFAULT 0,
    UploadDate DATETIME DEFAULT GETDATE()
)
Roles Table (AspNetRoles)
sql
CREATE TABLE AspNetRoles (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(256) -- Admin, Finance, Manager, Reviewer, Viewer
)

 Security Features
Authentication
Password hashing with Identity

Session management with sliding expiration

Account lockout on failed attempts

Secure cookie configuration

---
Authorization
Role-based access control

Controller-level authorization attributes

View-level permission checks

Action method restrictions

---
Data Protection
SQL injection prevention via EF Core

XSS protection with Razor encoding

CSRF tokens on all forms

Secure file upload validation

---
Performance Optimizations
Database
Indexed search fields

Efficient query design

Connection pooling

Lazy/eager loading optimization

---
Application
Cached user roles

Optimized LINQ queries

Minified static assets

Bundled CSS/JS

Troubleshooting
Common Issues
1. Database Connection Failed
Solution:

bash
# Check SQL Server service
services.msc

# Update connection string
# Ensure (localdb)\MSSQLLocalDB is running
sqllocaldb info MSSQLLocalDB
2. Migration Errors
Solution:

bash
# Drop and recreate database
dotnet ef database drop --force
dotnet ef database update
3. File Upload Issues
Solution:

Check wwwroot/uploads folder permissions

Verify file size limits in Program.cs

Ensure allowed file extensions

4. Authentication Problems
Solution:

Clear browser cookies

Check appsettings.json cookie settings

Verify user exists in AspNetUsers table

---
 API Endpoints
Authentication API
text
POST /Account/Login     - User login
POST /Account/Register  - User registration
POST /Account/Logout    - User logout
Documents API
text
GET    /Documents           - List all documents
GET    /Documents/{id}      - Get document details
POST   /Documents/Upload    - Upload new document
PUT    /Documents/{id}      - Update document
DELETE /Documents/{id}      - Delete document
Approval API
text
GET    /Approval           - Get approval queue
POST   /Approval/Approve   - Approve document
POST   /Approval/Reject    - Reject document
POST   /Approval/Reset     - Reset document status
Reports API
text
GET    /Reports           - View reports
GET    /Reports/ExportPdf - Export PDF
GET    /Reports/ExportExcel - Export Excel

--- 
 Workflow Diagrams
 ---
Document Approval Flow
text
[Document Uploaded]
        ↓
[Duplicate Check]
        ↓
    ┌─────┴─────┐
    │ Duplicate │   [No Duplicate]
    ↓           ↓
[Flagged]    [Status: Pending]
                ↓
        [Reviewer Actions]
                ↓
    ┌─────┬─────┬─────┐
    │     │     │     │
 [Approve] [Reject] [Request Info]
    ↓       ↓           ↓
[Process] [Notify]   [Follow-up]
User Registration Flow
text
[User Registration]
        ↓
[Email Validation]
        ↓
[Create User Account]
        ↓
[Assign Default Role (Viewer)]
        ↓
[Auto-login & Redirect]
        ↓
[Home Dashboard]
📊 Configuration Settings
App Settings Configuration
json
{
  "ApplicationSettings": {
    "MaxFileSizeMB": 10,
    "AllowedExtensions": ".pdf,.jpg,.png,.doc,.docx",
    "SessionTimeoutMinutes": 120,
    "DuplicateCheckEnabled": true
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "EnableSSL": true
  }
}
 Contributing

 ---
Development Workflow
Fork the repository

Create feature branch: git checkout -b feature/amazing-feature

Commit changes: git commit -m 'Add amazing feature'

Push to branch: git push origin feature/amazing-feature

Open Pull Request

---
Code Standards
Follow ASP.NET Core naming conventions

Use async/await for I/O operations

Include XML documentation comments

Write unit tests for new features

---
 License
This project is licensed under the MIT License - see the LICENSE file for details.

---
Acknowledgments
ASP.NET Core Documentation

Bootstrap 5

Font Awesome

Entity Framework Core

QuestPDF

ClosedXML

---
Future Enhancements
Planned Features
 Email notifications for approvals

 Mobile-responsive enhancements

 Advanced search with filters

 Dashboard analytics charts

 Bulk document operations

 Custom report templates

 Two-factor authentication

 Multi-language support
 
---
 Author :Azande Mnguni
 ---

