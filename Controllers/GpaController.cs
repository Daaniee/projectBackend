using Microsoft.AspNetCore.Mvc;
using projectbackend.Data;
using projectbackend.Models;
using Microsoft.EntityFrameworkCore;
using projectBackend.Models.Dto;

namespace projectbackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GpaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GpaController(ApplicationDbContext context)
        {
            _context = context;
        }

       [HttpPost("add")]
public async Task<IActionResult> AddRecords([FromBody] List<GpaRecordDto> dtoList)
{
    try
    {
        foreach (var dto in dtoList)
        {
            var studentExists = await _context.Students.AnyAsync(s => s.StudentId == dto.StudentId);
            if (!studentExists)
                return BadRequest(new { error = $"Student {dto.StudentId} does not exist." });

            var record = new GpaRecord
            {
                StudentId = dto.StudentId,
                Level = dto.Level,
                Semester = dto.Semester,
                GPA = dto.Gpa
            };

            _context.GpaRecords.Add(record);
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "GPA records added successfully" });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { error = ex.Message, stack = ex.StackTrace });
    }
}



        [HttpGet("history/{studentId}")]
        public async Task<IActionResult> GetHistory(int studentId)
        {
            var records = await _context.GpaRecords
                .Where(r => r.StudentId == studentId)
                .OrderBy(r => r.Level)
                .ThenBy(r => r.Semester)
                .ToListAsync();

            if (!records.Any())
                return NotFound("No GPA records found for this student.");

            return Ok(records);
        }
    }
}
