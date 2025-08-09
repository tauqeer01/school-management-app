using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementAPI.Data;
using SchoolManagementAPI.DTOs;
using SchoolManagementAPI.Models;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<ActionResult<DashboardStatsResponse>> GetDashboardStats()
        {
            var totalStudents = await _context.Students.CountAsync(s => s.IsActive);
            var totalTeachers = await _context.Teachers.CountAsync(t => t.IsActive);
            var totalClasses = await _context.Classes.CountAsync(c => c.IsActive);
            var totalAttendanceRecords = await _context.Attendances.CountAsync();

            // Calculate average attendance percentage
            var totalAttendance = await _context.Attendances.CountAsync(a => a.Status == AttendanceStatus.Present);
            var totalPossibleAttendance = await _context.Attendances.CountAsync();
            var averageAttendancePercentage = totalPossibleAttendance > 0 ? (double)totalAttendance / totalPossibleAttendance * 100 : 0;

            // Get top classes by student count
            var topClasses = await _context.Classes
                .Include(c => c.Students)
                .Where(c => c.IsActive)
                .Select(c => new ClassSummary
                {
                    Id = c.Id,
                    Name = c.Name,
                    Section = c.Section,
                    StudentCount = c.Students.Count(s => s.IsActive),
                    AttendancePercentage = 0 // This would need to be calculated based on actual attendance data
                })
                .OrderByDescending(c => c.StudentCount)
                .Take(5)
                .ToListAsync();

            // Get top teachers by class count
            var topTeachers = await _context.Teachers
                .Include(t => t.Classes)
                .Where(t => t.IsActive)
                .Select(t => new TeacherSummary
                {
                    Id = t.Id,
                    Name = t.Name,
                    Subject = t.Subject,
                    ClassCount = t.Classes.Count(c => c.IsActive),
                    StudentCount = t.Classes.Sum(c => c.Students.Count(s => s.IsActive))
                })
                .OrderByDescending(t => t.ClassCount)
                .Take(5)
                .ToListAsync();

            var stats = new DashboardStatsResponse
            {
                TotalStudents = totalStudents,
                TotalTeachers = totalTeachers,
                TotalClasses = totalClasses,
                TotalAttendanceRecords = totalAttendanceRecords,
                AverageAttendancePercentage = Math.Round(averageAttendancePercentage, 2),
                TopClasses = topClasses,
                TopTeachers = topTeachers
            };

            return Ok(stats);
        }

        [HttpGet("attendance-summary")]
        public async Task<ActionResult<IEnumerable<AttendanceSummaryResponse>>> GetAttendanceSummary([FromQuery] DateTime? date = null)
        {
            var targetDate = date ?? DateTime.Today;

            var classes = await _context.Classes
                .Include(c => c.Students)
                .Where(c => c.IsActive)
                .ToListAsync();

            var summaries = new List<AttendanceSummaryResponse>();

            foreach (var classItem in classes)
            {
                var attendance = await _context.Attendances
                    .Where(a => a.ClassId == classItem.Id && a.Date == targetDate)
                    .ToListAsync();

                var totalStudents = classItem.Students.Count(s => s.IsActive);
                var presentCount = attendance.Count(a => a.Status == AttendanceStatus.Present);
                var absentCount = attendance.Count(a => a.Status == AttendanceStatus.Absent);
                var attendancePercentage = totalStudents > 0 ? (double)presentCount / totalStudents * 100 : 0;

                summaries.Add(new AttendanceSummaryResponse
                {
                    TotalStudents = totalStudents,
                    PresentCount = presentCount,
                    AbsentCount = absentCount,
                    AttendancePercentage = Math.Round(attendancePercentage, 2),
                    Date = targetDate,
                    ClassName = classItem.Name
                });
            }

            return Ok(summaries);
        }
    }
}
