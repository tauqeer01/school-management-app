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
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public StudentsController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<IEnumerable<StudentResponse>>> GetStudents()
        {
            var students = await _context.Students
                .Include(s => s.Class)
                .Where(s => s.IsActive)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<StudentResponse>>(students);
            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<StudentResponse>> GetStudent(int id)
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            if (student == null)
            {
                return NotFound();
            }

            var response = _mapper.Map<StudentResponse>(student);
            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudentResponse>> CreateStudent(CreateStudentRequest request)
        {
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == request.Email || s.RollNumber == request.RollNumber);

            if (existingStudent != null)
            {
                return BadRequest(new { message = "Student with this email or roll number already exists" });
            }

            var student = _mapper.Map<Student>(request);
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<StudentResponse>(student);
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentRequest request)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => (s.Email == request.Email || s.RollNumber == request.RollNumber) && s.Id != id);

            if (existingStudent != null)
            {
                return BadRequest(new { message = "Student with this email or roll number already exists" });
            }

            _mapper.Map(request, student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            student.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("by-class/{classId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<IEnumerable<StudentResponse>>> GetStudentsByClass(int classId)
        {
            var students = await _context.Students
                .Include(s => s.Class)
                .Where(s => s.ClassId == classId && s.IsActive)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<StudentResponse>>(students);
            return Ok(response);
        }
    }
}
