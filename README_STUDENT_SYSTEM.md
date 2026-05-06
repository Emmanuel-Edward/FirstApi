# Student Management System

A comprehensive ASP.NET Core MVC application for managing student records with full CRUD functionality.

## Features

### 1. Model Design
The Student model includes the following fields:
- **Id** (int): Unique identifier for each student
- **Full Name** (string): Student's full name (required, 2-100 characters)
- **Email** (string): Student's email address (required, must be valid email format)
- **Age** (int): Student's age (required, range 16-60)
- **Course** (string): Course name (required, 2-100 characters)
- **Enrollment Date** (DateTime): Date of enrollment

### 2. Data Annotations & Validation

All validations are enforced using data annotations:

```csharp
[Required(ErrorMessage = "Full Name is required")]
[StringLength(100, MinimumLength = 2, ...)] // 2-100 characters

[Required(ErrorMessage = "Email is required")]
[EmailAddress(ErrorMessage = "Please enter a valid email address")]

[Required(ErrorMessage = "Age is required")]
[Range(16, 60, ErrorMessage = "Age must be between 16 and 60 years")]

[Required(ErrorMessage = "Course is required")]
[StringLength(100, MinimumLength = 2, ...)]
```

### 3. CRUD Operations

#### Create
- Navigate to `/Students/Create`
- Fill in the form with student details
- Form validation ensures all required fields are filled correctly
- Click "Create Student" to add to the database

#### Read
- **Index Page** (`/Students`): Displays a list of all students in a table format
- **Details Page** (`/Students/Details/{id}`): Shows complete information for a single student

#### Update
- Navigate to `/Students/Edit/{id}`
- Modify student information
- Form validation applies to all changes
- Click "Save Changes" to update the database

#### Delete
- Navigate to `/Students/Delete/{id}`
- Review student information
- Confirm deletion with a dedicated confirmation page
- Click "Yes, Delete Student" to remove from the database

### 4. Views

The system includes 5 Razor views:

1. **Index.cshtml** - Lists all students with action buttons
2. **Create.cshtml** - Form to add a new student
3. **Edit.cshtml** - Form to update student information
4. **Details.cshtml** - View complete student information
5. **Delete.cshtml** - Confirmation page before deletion

## Setup Instructions

### Prerequisites
- .NET Core SDK
- Visual Studio or Visual Studio Code
- SQL Server (or another database provider)

### Configuration

1. Update `appsettings.json` with your connection string:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=StudentManagementDB;Trusted_Connection=true;"
}
```

2. In `Startup.cs` or `Program.cs`, configure the DbContext:

```csharp
services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
```

3. Create and apply migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

4. Add the controller route in `Startup.cs`:

```csharp
app.UseEndpoints(endpoints => {
    endpoints.MapDefaultControllerRoute();
    endpoints.MapRazorPages();
});
```

## File Structure

```
Project/
├── Models/
│   └── Student.cs
├── Controllers/
│   └── StudentsController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Views/
│   └── Students/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       ├── Details.cshtml
│       └── Delete.cshtml
```

## Usage Examples

### Adding a New Student
1. Click "+Add New Student" on the Index page
2. Enter student details:
   - Full Name: "John Doe"
   - Email: "john@example.com"
   - Age: 20
   - Course: "Computer Science"
   - Enrollment Date: 2026-05-06
3. Click "Create Student"

### Editing a Student
1. Click "Edit" on the Index page next to the student
2. Modify desired fields
3. Click "Save Changes"

### Deleting a Student
1. Click "Delete" on the Index page next to the student
2. Review the confirmation page
3. Click "Yes, Delete Student" to confirm

## Validation Rules

- **Full Name**: Required, 2-100 characters
- **Email**: Required, must be a valid email format
- **Age**: Required, must be between 16 and 60
- **Course**: Required, 2-100 characters
- **Enrollment Date**: Required, must be a valid date

## Database Schema

| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | Primary Key, Auto-increment |
| FullName | nvarchar(100) | NOT NULL |
| Email | nvarchar(max) | NOT NULL |
| Age | int | NOT NULL |
| Course | nvarchar(100) | NOT NULL |
| EnrollmentDate | datetime2 | NOT NULL |

## Error Handling

- Model validation errors are displayed inline on forms
- 404 errors shown when student records are not found
- Database update exceptions are handled gracefully
