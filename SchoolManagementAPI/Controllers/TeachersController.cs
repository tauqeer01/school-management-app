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
    public class TeachersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public TeachersController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<TeacherResponse>>> GetTeachers()
        {
            var teachers = await _context.Teachers
                .Where(t => t.IsActive)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<TeacherResponse>>(teachers);
            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TeacherResponse>> GetTeacher(int id)
        {
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);

            if (teacher == null)
            {
                return NotFound();
            }

            var response = _mapper.Map<TeacherResponse>(teacher);
            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TeacherResponse>> CreateTeacher(CreateTeacherRequest request)
        {
            var existingTeacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Email == request.Email);

            if (existingTeacher != null)
            {
                return BadRequest(new { message = "Teacher with this email already exists" });
            }

            var teacher = _mapper.Map<Teacher>(request);
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<TeacherResponse>(teacher);
            return CreatedAtAction(nameof(GetTeacher), new { id = teacher.Id }, response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTeacher(int id, UpdateTeacherRequest request)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
            {
                return NotFound();
            }

            var existingTeacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Email == request.Email && t.Id != id);

            if (existingTeacher != null)
            {
                return BadRequest(new { message = "Teacher with this email already exists" });
            }

            _mapper.Map(request, teacher);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
            {
                return NotFound();
            }

            teacher.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
