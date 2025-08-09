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
    public class ClassesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ClassesController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<IEnumerable<ClassResponse>>> GetClasses()
        {
            var classes = await _context.Classes
                .Include(c => c.Teacher)
                .Where(c => c.IsActive)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<ClassResponse>>(classes);
            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<ClassResponse>> GetClass(int id)
        {
            var classItem = await _context.Classes
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (classItem == null)
            {
                return NotFound();
            }

            var response = _mapper.Map<ClassResponse>(classItem);
            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ClassResponse>> CreateClass(CreateClassRequest request)
        {
            var existingClass = await _context.Classes
                .FirstOrDefaultAsync(c => c.Name == request.Name && c.Section == request.Section);

            if (existingClass != null)
            {
                return BadRequest(new { message = "Class with this name and section already exists" });
            }

            var classItem = _mapper.Map<Class>(request);
            _context.Classes.Add(classItem);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<ClassResponse>(classItem);
            return CreatedAtAction(nameof(GetClass), new { id = classItem.Id }, response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateClass(int id, UpdateClassRequest request)
        {
            var classItem = await _context.Classes.FindAsync(id);
            if (classItem == null)
            {
                return NotFound();
            }

            var existingClass = await _context.Classes
                .FirstOrDefaultAsync(c => c.Name == request.Name && c.Section == request.Section && c.Id != id);

            if (existingClass != null)
            {
                return BadRequest(new { message = "Class with this name and section already exists" });
            }

            _mapper.Map(request, classItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var classItem = await _context.Classes.FindAsync(id);
            if (classItem == null)
            {
                return NotFound();
            }

            classItem.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
