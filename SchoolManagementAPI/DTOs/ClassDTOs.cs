using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.DTOs
{
    public class CreateClassRequest
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;
        
        [Required]
        public int TeacherId { get; set; }
    }

    public class UpdateClassRequest
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;
        
        [Required]
        public int TeacherId { get; set; }
    }

    public class ClassResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
