namespace projectBackend.Models.Dto
{
    public class GpaRecordDto
    {
        public int StudentId { get; set; }
        public int Level { get; set; }
        public string? Semester { get; set; }
        public float Gpa { get; set; }
    }
}
