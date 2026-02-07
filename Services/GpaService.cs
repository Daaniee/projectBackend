using System.Linq;
using projectbackend.Data;
using projectbackend.Models;
using projectbackend.ML;

namespace projectbackend.Services
{
    public class GpaService
    {
        private readonly ApplicationDbContext _context;

        public GpaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public StudentFeatures? BuildFeatures(int studentId, int targetLevel)
        {
            var records = _context.GpaRecords
                .Where(r => r.StudentId == studentId && r.Level < targetLevel)
                .OrderBy(r => r.Level)
                .ThenBy(r => r.Semester)
                .ToList();

            if (!records.Any()) return null;

            float avgPreviousLevels = records.Average(r => r.GPA);
            float gpaTrend = records.Last().GPA - records.First().GPA;
            int failedSemesters = records.Count(r => r.GPA < 2.0);

            return new StudentFeatures
            {
                AvgPreviousLevels = avgPreviousLevels,
                GPATrend = gpaTrend,
                FailedSemesters = failedSemesters
            };
        }
    }
}
