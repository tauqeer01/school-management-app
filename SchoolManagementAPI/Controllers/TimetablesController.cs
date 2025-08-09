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
    public class TimetablesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public TimetablesController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<IEnumerable<TimetableResponse>>> GetTimetables()
        {
            var timetables = await _context.Timetables
                .Include(t => t.Class)
                .Include(t => t.Teacher)
                .Where(t => t.IsActive)
                .OrderBy(t => t.Day)
                .ThenBy(t => t.Time)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<TimetableResponse>>(timetables);
            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<ActionResult<TimetableResponse>> GetTimetable(int id)
        {
            var timetable = await _context.Timetables
                .Include(t => t.Class)
                .Include(t => t.Teacher)
                .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);

            if (timetable == null)
            {
                return NotFound();
            }

            var response = _mapper.Map<TimetableResponse>(timetable);
            return Ok(response);
        }

        [HttpGet("class/{classId}")]
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<ActionResult<IEnumerable<TimetableResponse>>> GetTimetableByClass(int classId)
        {
            var timetables = await _context.Timetables
                .Include(t => t.Class)
                .Include(t => t.Teacher)
                .Where(t => t.ClassId == classId && t.IsActive)
                .OrderBy(t => t.Day)
                .ThenBy(t => t.Time)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<TimetableResponse>>(timetables);
            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TimetableResponse>> CreateTimetable(CreateTimetableRequest request)
        {
            var existingTimetable = await _context.Timetables
                .FirstOrDefaultAsync(t => t.ClassId == request.ClassId && t.Day == request.Day && t.Time == request.Time && t.IsActive);

            if (existingTimetable != null)
            {
                return BadRequest(new { message = "Timetable slot already exists for this class, day and time" });
            }

            var timetable = _mapper.Map<Timetable>(request);
            _context.Timetables.Add(timetable);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<TimetableResponse>(timetable);
            return CreatedAtAction(nameof(GetTimetable), new { id = timetable.Id }, response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTimetable(int id, UpdateTimetableRequest request)
        {
            var timetable = await _context.Timetables.FindAsync(id);
            if (timetable == null)
            {
                return NotFound();
            }

            var existingTimetable = await _context.Timetables
                .FirstOrDefaultAsync(t => t.ClassId == request.ClassId && t.Day == request.Day && t.Time == request.Time && t.Id != id && t.IsActive);

            if (existingTimetable != null)
            {
                return BadRequest(new { message = "Timetable slot already exists for this class, day and time" });
            }

            _mapper.Map(request, timetable);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTimetable(int id)
        {
            var timetable = await _context.Timetables.FindAsync(id);
            if (timetable == null)
            {
                return NotFound();
            }

            timetable.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
