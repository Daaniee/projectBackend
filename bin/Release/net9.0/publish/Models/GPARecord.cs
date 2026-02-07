using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectbackend.Models
{
    public class GpaRecord
    {
        [Key]
        public int GpaRecordId { get; set; }
        public int StudentId { get; set; }

        public int Level { get; set; }       // e.g., 100, 200, 300, 400
        public string? Semester { get; set; } // "First" or "Second"
        public float GPA { get; set; }

        public Student? Student { get; set; }

    }
}