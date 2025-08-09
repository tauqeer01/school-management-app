using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.DTOs
{
    public class CreateTeacherRequest
    {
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
    }

    public class UpdateTeacherRequest
    {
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
    }

    public class TeacherResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
