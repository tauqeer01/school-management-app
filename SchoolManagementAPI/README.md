# School Management API

A comprehensive ASP.NET Core Web API for managing school operations including students, teachers, classes, attendance, and timetables.

## Features

- **Authentication & Authorization**: JWT-based authentication with role-based access control
- **User Management**: Admin, Teacher, and Student roles
- **Student Management**: CRUD operations for student records
- **Teacher Management**: CRUD operations for teacher records
- **Class Management**: CRUD operations for class records
- **Attendance Tracking**: Mark and view attendance records
- **Timetable Management**: CRUD operations for timetable records
- **Dashboard Statistics**: Get overview statistics and summaries
- **Database**: SQLite with Entity Framework Core
- **AutoMapper**: For clean DTO mappings
- **Swagger Documentation**: Interactive API documentation

## Tech Stack

- **.NET 8.0**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQLite Database**
- **ASP.NET Core Identity**
- **JWT Authentication**
- **AutoMapper**
- **Swagger/OpenAPI**

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
2. Navigate to the project directory
3. Run the following commands:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

The API will be available at `http://localhost:5000`

### Default Admin User

- **Email**: admin@school.com
- **Password**: Admin123!
- **Role**: Admin

## API Endpoints

### Authentication

#### Login
```
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@school.com",
  "password": "Admin123!"
}
```

#### Register (Admin only)
```
POST /api/auth/register
Authorization: Bearer {token}
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@school.com",
  "password": "Password123!",
  "role": "Teacher"
}
```

### Students

#### Get All Students (Admin, Teacher)
```
GET /api/students
Authorization: Bearer {token}
```

#### Get Student by ID (Admin, Teacher)
```
GET /api/students/{id}
Authorization: Bearer {token}
```

#### Create Student (Admin only)
```
POST /api/students
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Alice Johnson",
  "email": "alice.johnson@student.com",
  "classId": 1,
  "rollNumber": "10A001",
  "dateOfBirth": "2008-03-15T00:00:00"
}
```

#### Update Student (Admin only)
```
PUT /api/students/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Alice Johnson Updated",
  "email": "alice.updated@student.com",
  "classId": 1,
  "rollNumber": "10A001",
  "dateOfBirth": "2008-03-15T00:00:00"
}
```

#### Delete Student (Admin only)
```
DELETE /api/students/{id}
Authorization: Bearer {token}
```

#### Get Students by Class (Admin, Teacher)
```
GET /api/students/by-class/{classId}
Authorization: Bearer {token}
```

### Teachers

#### Get All Teachers (Admin)
```
GET /api/teachers
Authorization: Bearer {token}
```

#### Get Teacher by ID (Admin)
```
GET /api/teachers/{id}
Authorization: Bearer {token}
```

#### Create Teacher (Admin only)
```
POST /api/teachers
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "John Smith",
  "email": "john.smith@school.com",
  "subject": "Mathematics",
  "phone": "123-456-7890"
}
```

#### Update Teacher (Admin only)
```
PUT /api/teachers/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "John Smith Updated",
  "email": "john.updated@school.com",
  "subject": "Advanced Mathematics",
  "phone": "123-456-7890"
}
```

#### Delete Teacher (Admin only)
```
DELETE /api/teachers/{id}
Authorization: Bearer {token}
```

### Classes

#### Get All Classes (Admin, Teacher)
```
GET /api/classes
Authorization: Bearer {token}
```

#### Get Class by ID (Admin, Teacher)
```
GET /api/classes/{id}
Authorization: Bearer {token}
```

#### Create Class (Admin only)
```
POST /api/classes
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Class 10A",
  "section": "A",
  "teacherId": 1
}
```

#### Update Class (Admin only)
```
PUT /api/classes/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Class 10A Updated",
  "section": "A",
  "teacherId": 1
}
```

#### Delete Class (Admin only)
```
DELETE /api/classes/{id}
Authorization: Bearer {token}
```

### Attendance

#### Mark Attendance (Admin, Teacher)
```
POST /api/attendance/mark
Authorization: Bearer {token}
Content-Type: application/json

{
  "classId": 1,
  "date": "2024-01-15T00:00:00",
  "students": [
    {
      "studentId": 1,
      "status": 0,
      "remarks": null
    },
    {
      "studentId": 2,
      "status": 1,
      "remarks": "Absent"
    }
  ]
}
```

#### Get Attendance by Class (Admin, Teacher)
```
GET /api/attendance/class/{classId}?date=2024-01-15
Authorization: Bearer {token}
```

#### Get Attendance by Student (Admin, Teacher, Student)
```
GET /api/attendance/student/{studentId}?startDate=2024-01-01&endDate=2024-01-31
Authorization: Bearer {token}
```

#### Get Attendance Summary (Admin, Teacher)
```
GET /api/attendance/summary/class/{classId}?date=2024-01-15
Authorization: Bearer {token}
```

### Timetables

#### Get All Timetables (Admin, Teacher)
```
GET /api/timetables
Authorization: Bearer {token}
```

#### Get Timetable by ID (Admin, Teacher)
```
GET /api/timetables/{id}
Authorization: Bearer {token}
```

#### Get Timetable by Class (Admin, Teacher, Student)
```
GET /api/timetables/class/{classId}
Authorization: Bearer {token}
```

#### Create Timetable (Admin only)
```
POST /api/timetables
Authorization: Bearer {token}
Content-Type: application/json

{
  "classId": 1,
  "subject": "Mathematics",
  "teacherId": 1,
  "day": 0,
  "time": "08:00:00"
}
```

#### Update Timetable (Admin only)
```
PUT /api/timetables/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "classId": 1,
  "subject": "Advanced Mathematics",
  "teacherId": 1,
  "day": 0,
  "time": "09:00:00"
}
```

#### Delete Timetable (Admin only)
```
DELETE /api/timetables/{id}
Authorization: Bearer {token}
```

### Dashboard

#### Get Dashboard Statistics (Admin only)
```
GET /api/dashboard/stats
Authorization: Bearer {token}
```

#### Get Attendance Summary (Admin only)
```
GET /api/dashboard/attendance-summary?date=2024-01-15
Authorization: Bearer {token}
```

## Role-Based Access Control

### Admin
- Full access to all endpoints
- Can create, update, delete all entities
- Can manage users and roles
- Can view dashboard statistics

### Teacher
- Can view students and classes
- Can mark attendance for their classes
- Can view timetables
- Can view attendance records

### Student
- Can view their own attendance records
- Can view timetables for their class

## Database Schema

### Entities

#### ApplicationUser (Identity)
- Id (string)
- FirstName (string)
- LastName (string)
- Email (string)
- CreatedAt (DateTime)
- IsActive (bool)

#### Student
- Id (int)
- Name (string)
- Email (string)
- ClassId (int)
- RollNumber (string)
- DateOfBirth (DateTime)
- CreatedAt (DateTime)
- IsActive (bool)

#### Teacher
- Id (int)
- Name (string)
- Email (string)
- Subject (string)
- Phone (string)
- CreatedAt (DateTime)
- IsActive (bool)

#### Class
- Id (int)
- Name (string)
- Section (string)
- TeacherId (int)
- CreatedAt (DateTime)
- IsActive (bool)

#### Attendance
- Id (int)
- Date (DateTime)
- ClassId (int)
- StudentId (int)
- Status (AttendanceStatus enum)
- Remarks (string)
- CreatedAt (DateTime)

#### Timetable
- Id (int)
- ClassId (int)
- Subject (string)
- TeacherId (int)
- Day (DayOfWeek enum)
- Time (TimeSpan)
- CreatedAt (DateTime)
- IsActive (bool)

## Demo Data

The application comes with pre-seeded demo data including:

- **Admin User**: admin@school.com / Admin123!
- **5 Teachers**: John Smith, Sarah Johnson, Michael Brown, Emily Davis, David Wilson
- **5 Classes**: Class 10A, Class 10B, Class 11A, Class 11B, Class 12A
- **15 Students**: 3 students per class
- **Timetables**: Sample timetables for each class
- **Attendance Records**: Sample attendance data for the last 5 days

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=SchoolManagement.db"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyHereThatIsAtLeast32CharactersLong",
    "Issuer": "SchoolManagementAPI",
    "Audience": "SchoolManagementAPI"
  }
}
```

## Swagger Documentation

Once the application is running, you can access the interactive API documentation at:
`http://localhost:5000/swagger`

## Testing the API

1. Start the application: `dotnet run`
2. Open Swagger UI: `http://localhost:5000/swagger`
3. Use the login endpoint to get a JWT token
4. Use the "Authorize" button in Swagger to add the Bearer token
5. Test the various endpoints

## Sample API Calls

### Login
```bash
curl -X POST "http://localhost:5000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@school.com",
    "password": "Admin123!"
  }'
```

### Get All Students
```bash
curl -X GET "http://localhost:5000/api/students" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Mark Attendance
```bash
curl -X POST "http://localhost:5000/api/attendance/mark" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "classId": 1,
    "date": "2024-01-15T00:00:00",
    "students": [
      {
        "studentId": 1,
        "status": 0,
        "remarks": null
      }
    ]
  }'
```

## Error Handling

The API returns appropriate HTTP status codes and error messages:

- **200 OK**: Successful operation
- **201 Created**: Resource created successfully
- **400 Bad Request**: Invalid request data
- **401 Unauthorized**: Missing or invalid authentication
- **403 Forbidden**: Insufficient permissions
- **404 Not Found**: Resource not found
- **500 Internal Server Error**: Server error

## Security Features

- JWT-based authentication
- Role-based authorization
- Password hashing with ASP.NET Core Identity
- Input validation with Data Annotations
- SQL injection protection with Entity Framework Core
- CORS configuration for cross-origin requests

## Future Enhancements

- Refresh token implementation
- Email notifications
- File upload for student photos
- Advanced reporting and analytics
- Real-time notifications
- Mobile app support
- Integration with external systems
