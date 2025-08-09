using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.Models
{
    public enum AttendanceStatus
    {
        Present,
        Absent
    }

    public class Attendance
    {
        public int Id { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;
        
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        
        [Required]
        public AttendanceStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Remarks { get; set; }
    }
}
