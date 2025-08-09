namespace SchoolManagementAPI.DTOs
{
    public class DashboardStatsResponse
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }
        public int TotalAttendanceRecords { get; set; }
        public double AverageAttendancePercentage { get; set; }
        public List<ClassSummary> TopClasses { get; set; } = new List<ClassSummary>();
        public List<TeacherSummary> TopTeachers { get; set; } = new List<TeacherSummary>();
    }

    public class ClassSummary
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public double AttendancePercentage { get; set; }
    }

    public class TeacherSummary
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int ClassCount { get; set; }
        public int StudentCount { get; set; }
    }
}
