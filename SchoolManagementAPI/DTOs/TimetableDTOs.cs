using SchoolManagementAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.DTOs
{
    public class CreateTimetableRequest
    {
        [Required]
        public int ClassId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        public int TeacherId { get; set; }
        
        [Required]
        public Models.DayOfWeek Day { get; set; }
        
        [Required]
        public TimeSpan Time { get; set; }
    }

    public class UpdateTimetableRequest
    {
        [Required]
        public int ClassId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        public int TeacherId { get; set; }
        
        [Required]
        public Models.DayOfWeek Day { get; set; }
        
        [Required]
        public TimeSpan Time { get; set; }
    }

    public class TimetableResponse
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public Models.DayOfWeek Day { get; set; }
        public TimeSpan Time { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
