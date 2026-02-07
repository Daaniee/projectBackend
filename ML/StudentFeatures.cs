using Microsoft.ML.Data;

namespace projectbackend.ML
{
    public class StudentFeatures
    {
        [LoadColumn(0)]
        public float AvgPreviousLevels { get; set; }

        [LoadColumn(1)]
        public float GPATrend { get; set; }

        [LoadColumn(2)]
        public float FailedSemesters { get; set; }

        // This is the label (the value we want to predict)
        [LoadColumn(3)]
        [ColumnName("Label")]
        public float GPA { get; set; }
    }
}
