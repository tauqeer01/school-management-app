using SchoolManagementAPI.Models;

namespace SchoolManagementAPI.DTOs
{
    public class MarkAttendanceRequest
    {
        public int ClassId { get; set; }
        public DateTime Date { get; set; }
        public List<StudentAttendance> Students { get; set; } = new List<StudentAttendance>();
    }

    public class StudentAttendance
    {
        public int StudentId { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }
    }

    public class AttendanceResponse
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AttendanceSummaryResponse
    {
        public int TotalStudents { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public double AttendancePercentage { get; set; }
        public DateTime Date { get; set; }
        public string ClassName { get; set; } = string.Empty;
    }
}
