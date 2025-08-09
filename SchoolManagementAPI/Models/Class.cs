using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.Models
{
    public class Class
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;
        
        public int? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();
    }
}
