using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.Models
{
    public enum DayOfWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    }

    public class Timetable
    {
        public int Id { get; set; }
        
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;
        
        [Required]
        [StringLength(50)]
        public string Subject { get; set; } = string.Empty;
        
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
        
        [Required]
        public DayOfWeek Day { get; set; }
        
        [Required]
        public TimeSpan Time { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
