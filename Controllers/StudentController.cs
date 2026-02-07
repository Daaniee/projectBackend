using Microsoft.AspNetCore.Mvc;
using projectbackend.Data;
using projectbackend.Models;
using projectbackend.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace projectbackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

       [HttpPost("register")]
public async Task<IActionResult> Register([FromBody] registerDTO dto)
{
    // Check if matric number already exists
    if (await _context.Students.AnyAsync(s => s.MatricNumber == dto.MatricNumber))
    return BadRequest(new { error = "Matric number already exists." });


    // Create new student and hash password
    var student = new Student
    {
        MatricNumber = dto.MatricNumber,
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        PasswordHash = HashPassword(dto.Password)
    };

    // Save to database
    _context.Students.Add(student);
    await _context.SaveChangesAsync();

    // Return success response
    return Ok(new 
    { 
        Message = "Student registered successfully", 
        student.StudentId 
    });
}


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.MatricNumber == request.MatricNumber);

            if (student == null)
                return Unauthorized("Invalid matric number or password.");

            var hashed = HashPassword(request.Password);
            if (student.PasswordHash != hashed)
                return Unauthorized("Invalid matric number or password.");

            return Ok(new { Message = "Login successful", student.StudentId, student.FirstName });
        }

        [HttpGet("dashboard/{studentId}")]
        public async Task<IActionResult> GetDashboard(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.GpaRecords)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null)
                return NotFound("Student not found.");

            // Calculate CGPA (simple average of GPA records for now)
            double cgpa = student.GpaRecords.Any()
                ? student.GpaRecords.Average(r => r.GPA)
                : 0.0;

            // Graduation class prediction (basic rules)
            string graduationClass = cgpa >= 4.5 ? "First Class"
                : cgpa >= 3.5 ? "Second Class Upper"
                : cgpa >= 2.5 ? "Second Class Lower"
                : "Third Class";

            // Risk assessment (basic rule)
            string risk = cgpa < 2.5 ? "High" : "Low";

            // Performance trend (compare first vs last GPA)
            string trend = student.GpaRecords.Count > 1
                ? (student.GpaRecords.Last().GPA - student.GpaRecords.First().GPA) >= 0
                    ? "Improving"
                    : "Declining"
                : "Stable";

            // Return JSON response
            return Ok(new
            {
                studentName = student.FirstName + " " + student.LastName,
                cgpa,
                graduationClass,
                risk,
                trend,
                gpaRecords = student.GpaRecords.Select(r => r.GPA).ToList()
            });
        }

    }
}