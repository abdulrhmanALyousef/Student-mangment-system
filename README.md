# Students Management 

A comprehensive application built on **ASP.NET Core 8** using the **MVC** pattern for managing students and academic courses with high efficiency, clean architecture, and scalability.

---

## 💡 Project Idea

**Students Management** is an integrated system for managing student and course affairs, offering:

### Core Features:
- ✅ **Comprehensive Student Management** - Add, edit, delete, and view student data
- ✅ **Course Management** - Create and manage courses and instructors
- ✅ **Student Enrollment in Courses** - Link students to courses easily
---

## 🏗️ Project Overview

Students Management follows the **Model-View-Controller (MVC)** architecture pattern with focus on:
- **No business logic in Views** - Views are purely for presentation
- **Controllers handle requests** - Controllers manage user input and coordinate between models and views
- **Models handle data** - Models contain data structures and database operations
- **Clean folder structure** - Organized into `/Models`, `/Views`, `/Controllers`, `/Data`, and `/Migrations`

---

## 📁 Project Structure

```
StudentsManagement/
├── Models/                     # Data Models
│   ├── Student.cs              # Student Entity - Student data and relationships
│   ├── Course.cs               # Course Entity - Course information
│   ├── StudentCourse.cs        # Junction Entity - Student-Course relationship
│   └── ErrorViewModel.cs       # Error view model
│
├── Controllers/                # Controllers
│   ├── StudentController.cs    # Student operations (CRUD)
│   └── CourseController.cs     # Course operations (CRUD)
│
├── Views/                      # User Views (Razor Templates)
│   ├── Student/
│   │   ├── Index.cshtml        # List all students
│   │   ├── Create.cshtml       # Add new student form
│   │   ├── Edit.cshtml         # Edit student data form
│   │   ├── Delete.cshtml       # Delete student confirmation
│   │   └── Manage.cshtml       # Manage student courses
│   │
│   ├── Course/
│   │   ├── Index.cshtml        # List all courses
│   │   ├── Create.cshtml       # Add new course form
│   │   ├── Edit.cshtml         # Edit course form
│   │   ├── Delete.cshtml       # Delete course confirmation
│   │   ├── AddStudents.cshtml  # Add students to course
│   │   └── EnrollStudent.cshtml # Enroll student in course
│   │
│   └── Shared/                 # Shared Views
│       ├── _Layout.cshtml      # Main layout template
│       └── _ValidationScriptsPartial.cshtml # Validation scripts
│
├── Data/                       # Data Layer
│   └── ApplicationDbContext.cs # EF Core database context
│
├── Migrations/                 # EF Core Migrations
│   ├── InitialCreate.cs
│   ├── InitialCreate.Designer.cs
│   └── ApplicationDbContextModelSnapshot.cs
│
├── wwwroot/                    # Static Files
│   ├── css/
│   │   └── site.css
│   ├── js/
│   │   └── site.js
│   └── lib/                    # Libraries (Bootstrap, jQuery)
│
├── Properties/
│   └── launchSettings.json    # Launch settings
│
├── Program.cs                 # Application configuration and startup
├── appsettings.json          # Configuration and connection strings
└── TrackAttend.csproj        # Project file with dependencies
```

---

## ✨ Key Features

### 👤 Student Management

#### Basic Operations (CRUD):
- **✅ Add New Student** - Input student information (name, class, contact info)
- **✅ View Student List** - Comprehensive list of all students with search and filtering
- **✅ Edit Student Data** - Update all student information
- **✅ Delete Student** - Remove student from system (with cascading deletions)
- **✅ View Student Details** - Complete student information and enrolled courses

---
### 📚 Course Management

#### Basic Operations (CRUD):
- **✅ Create New Course** - Add course with information and instructor
- **✅ View Course List** - List of all available courses
- **✅ Edit Course** - Update course information, instructor, and description
- **✅ Delete Course** - Remove course from system
- **✅ View Course Details** - Course information and enrolled students



---

### 🔗 Student Enrollment Management

- **✅ Enroll Student in Course** - Link student to course easily
- **✅ View Student Courses** - See all courses student is enrolled in
- **✅ Bulk Enrollment** - Register multiple students in one course
- **✅ Unenroll Student** - Remove student from specific course
- **✅ Advanced Management** - Easy interface for managing student-course relationships

---

## 📊 Data Models | Database Schema

### 1. Student
```csharp
public class Student
{
    public int StudentID { get; set; }              // Unique student identifier
    public string Name { get; set; }                // Student name (required, max 100)
    public string Class { get; set; }               // Class (required, max 50)
    public string ContactInfo { get; set; }         // Contact information (required, max 20)
    public DateTime CreatedAt { get; set; }         // Creation date
    
    // Relationships
    public ICollection<StudentCourse> StudentCourses { get; set; }  // Enrolled courses
}
```

### 2. Course
```csharp
public class Course
{
    public int CourseID { get; set; }              // Unique course identifier
    public string CourseName { get; set; }         // Course name (required, max 100)
    public string? Description { get; set; }       // Course description (optional, max 500)
    public string Instructor { get; set; }         // Instructor name (required, max 100)
    public DateTime CreatedAt { get; set; }        // Creation date
    
    // Relationships
    public ICollection<StudentCourse> StudentCourses { get; set; }  // Enrolled students
}
```

### 3. StudentCourse (Junction Table - Many-to-Many)
```csharp
public class StudentCourse
{
    public int StudentCourseID { get; set; }      // Unique relationship identifier
    public int StudentID { get; set; }             // Student ID (foreign key)
    public int CourseID { get; set; }              // Course ID (foreign key)
    
    // Navigation Properties
    public Student? Student { get; set; }          // Associated student
    public Course? Course { get; set; }            // Associated course
}
```

---

## 🎮 Controllers

### StudentController
```
GET  /Student              → List students with search and filtering
GET  /Student/Create       → Add student form
POST /Student/Create       → Save new student
GET  /Student/Edit/{id}    → Edit student form
POST /Student/Edit/{id}    → Save student updates
GET  /Student/Delete/{id}  → Delete confirmation
POST /Student/Delete/{id}  → Delete student
GET  /Student/Manage/{id}  → Manage student courses
```

### CourseController
```
GET  /Course               → List all courses
GET  /Course/Create        → Add course form
POST /Course/Create        → Save new course
GET  /Course/Edit/{id}     → Edit course form
POST /Course/Edit/{id}     → Save course updates
GET  /Course/Delete/{id}   → Delete confirmation
POST /Course/Delete/{id}   → Delete course
GET  /Course/AddStudents/{id} → Add students to course
GET  /Course/EnrollStudent → Enroll student in course
```

---

## 🗄️ Database

### Technology Stack:
- **Database:** SQLite (local file-based)
- **ORM:** Entity Framework Core 8.0
- **Connection String:** `Data Source=TrackAttend.db`

### Database Features:
- ✅ Automatic migrations on application startup
- ✅ Foreign key constraints
- ✅ Cascade delete on student removal
- ✅ Indexed columns for performance optimization

### Main Tables:
```sql
-- Students Table
Students (StudentID, Name, Class, ContactInfo, CreatedAt)

-- Courses Table
Courses (CourseID, CourseName, Description, Instructor, CreatedAt)

-- Junction Table (Many-to-Many)
StudentCourses (StudentCourseID, StudentID, CourseID)
```

---

## 🚀 Getting Started

### Prerequisites:
- **.NET 8 SDK** or later
- **Visual Studio Code** or **Visual Studio**
- **Node.js** (optional, for frontend libraries)

### Installation & Running:

#### 1. Restore Dependencies
```bash
cd /Users/bdalrhmnalywsf/Documents/TrackAttend
dotnet restore
```

#### 2. Build the Project
```bash
dotnet build
```

#### 3. Run the Application
```bash
dotnet run --project StudentsMangment
```

#### 4. Access the Application
- Open your browser and navigate to: `http://localhost:5289`
- You'll be automatically redirected to the home page

### Database:
The application automatically:
- ✅ Creates SQLite database (`TrackAttend.db`) on first run
- ✅ Applies migrations automatically
- ✅ Creates tables and relationships

---

## 🔗 Default Routes

| Feature | URL |
|---------|-----|
| Home Page | `/` |
| Student List | `/Student` |
| Add Student | `/Student/Create` |
| Edit Student | `/Student/Edit/{id}` |
| Delete Student | `/Student/Delete/{id}` |
| Manage Student Courses | `/Student/Manage/{id}` |
| Course List | `/Course` |
| Add Course | `/Course/Create` |
| Edit Course | `/Course/Edit/{id}` |
| Delete Course | `/Course/Delete/{id}` |
| Add Students to Course | `/Course/AddStudents/{id}` |
| Enroll Student | `/Course/EnrollStudent` |

---

## ✅ Validation Rules

### When Creating/Editing Student:
- **Name:** Required, max 100 characters
- **Class:** Required, max 50 characters
- **Contact Info:** Required, max 20 characters

### When Creating/Editing Course:
- **Course Name:** Required, max 100 characters
- **Description:** Optional, max 500 characters
- **Instructor Name:** Required, max 100 characters

### When Enrolling Student in Course:
- Prevent duplicate enrollment (one student per course only)
- Verify student and course existence

---

## 🏛️ Architecture Principles

### 1. Separation of Concerns
- **Controllers:** Handle requests and coordinate between components
- **Models:** Data structures and database operations
- **Views:** Display information only

### 2. DRY (Don't Repeat Yourself)
- Reusable view components
- Consistent filtering patterns
- Unified design conventions

### 3. Maintainability
- Clear folder structure
- Descriptive naming conventions
- Comprehensive error handling
- Logging for debugging


---

## 💻 Development Notes

### Adding New Features:
1. Create/modify model in `/Models`
2. Update `ApplicationDbContext.cs` if schema changes
3. Create migration file in `/Migrations` (if needed)
4. Create controller in `/Controllers`
5. Create views in `/Views/{ControllerName}`

### Database Modifications:
- Create new migration files for schema changes
- Update `ApplicationDbContextModelSnapshot.cs`
- Test migrations before deployment

---

## 🛠️ Technologies Used

- **Framework:** ASP.NET Core 8
- **Language:** C# 12
- **Database:** SQLite
- **ORM:** Entity Framework Core 8.0
- **Frontend:** HTML5, CSS3, Bootstrap 5
- **Architecture:** MVC (Model-View-Controller)
- **Build Tool:** .NET CLI / MSBuild

---

## 🚀 Future Enhancements

- 🔐 Authentication and Authorization
- 👥 User Roles (Admin, Teacher, Student)


---



