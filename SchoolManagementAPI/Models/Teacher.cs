using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Subject { get; set; } = string.Empty;
        
        [Phone]
        public string Phone { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public ICollection<Class> Classes { get; set; } = new List<Class>();
        public ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();
    }
}
