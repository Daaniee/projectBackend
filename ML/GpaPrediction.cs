using Microsoft.ML.Data;

namespace projectbackend.ML
{
    public class GpaPrediction
    {
        // ML.NET regression outputs a column called "Score"
        [ColumnName("Score")]
        public float PredictedGpa { get; set; }

        // This is not learned by ML.NET, we compute it ourselves
        public bool AtRisk { get; set; }
    }
}
