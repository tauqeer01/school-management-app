using AutoMapper;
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
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public AttendanceController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpPost("mark")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult> MarkAttendance(MarkAttendanceRequest request)
        {
            var classItem = await _context.Classes
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == request.ClassId && c.IsActive);

            if (classItem == null)
            {
                return NotFound(new { message = "Class not found" });
            }

            // Remove existing attendance records for this class and date
            var existingAttendance = await _context.Attendances
                .Where(a => a.ClassId == request.ClassId && a.Date == request.Date)
                .ToListAsync();

            _context.Attendances.RemoveRange(existingAttendance);

            // Add new attendance records
            var attendanceRecords = new List<Attendance>();
            foreach (var studentAttendance in request.Students)
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Id == studentAttendance.StudentId && s.ClassId == request.ClassId);

                if (student != null)
                {
                    attendanceRecords.Add(new Attendance
                    {
                        Date = request.Date,
                        ClassId = request.ClassId,
                        StudentId = studentAttendance.StudentId,
                        Status = studentAttendance.Status,
                        Remarks = studentAttendance.Remarks
                    });
                }
            }

            _context.Attendances.AddRange(attendanceRecords);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Attendance marked successfully" });
        }

        [HttpGet("class/{classId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<IEnumerable<AttendanceResponse>>> GetAttendanceByClass(int classId, [FromQuery] DateTime? date = null)
        {
            var query = _context.Attendances
                .Include(a => a.Class)
                .Include(a => a.Student)
                .Where(a => a.ClassId == classId);

            if (date.HasValue)
            {
                query = query.Where(a => a.Date == date.Value);
            }

            var attendance = await query.ToListAsync();
            var response = _mapper.Map<IEnumerable<AttendanceResponse>>(attendance);
            return Ok(response);
        }

        [HttpGet("student/{studentId}")]
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<ActionResult<IEnumerable<AttendanceResponse>>> GetAttendanceByStudent(int studentId, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            var query = _context.Attendances
                .Include(a => a.Class)
                .Include(a => a.Student)
                .Where(a => a.StudentId == studentId);

            if (startDate.HasValue)
            {
                query = query.Where(a => a.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.Date <= endDate.Value);
            }

            var attendance = await query.OrderByDescending(a => a.Date).ToListAsync();
            var response = _mapper.Map<IEnumerable<AttendanceResponse>>(attendance);
            return Ok(response);
        }

        [HttpGet("summary/class/{classId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<AttendanceSummaryResponse>> GetAttendanceSummary(int classId, [FromQuery] DateTime date)
        {
            var classItem = await _context.Classes
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == classId && c.IsActive);

            if (classItem == null)
            {
                return NotFound(new { message = "Class not found" });
            }

            var attendance = await _context.Attendances
                .Where(a => a.ClassId == classId && a.Date == date)
                .ToListAsync();

            var totalStudents = classItem.Students.Count(s => s.IsActive);
            var presentCount = attendance.Count(a => a.Status == AttendanceStatus.Present);
            var absentCount = attendance.Count(a => a.Status == AttendanceStatus.Absent);
            var attendancePercentage = totalStudents > 0 ? (double)presentCount / totalStudents * 100 : 0;

            var summary = new AttendanceSummaryResponse
            {
                TotalStudents = totalStudents,
                PresentCount = presentCount,
                AbsentCount = absentCount,
                AttendancePercentage = Math.Round(attendancePercentage, 2),
                Date = date,
                ClassName = classItem.Name
            };

            return Ok(summary);
        }
    }
}
