using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;
        
        [Required]
        [StringLength(20)]
        public string RollNumber { get; set; } = string.Empty;
        
        public DateTime DateOfBirth { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
