using Microsoft.ML;

namespace projectbackend.ML
{
    public class Predictor
    {
        private readonly MLContext mlContext;
        private readonly PredictionEngine<StudentFeatures, GpaPrediction> engine;

        public Predictor(string modelPath)
        {
            mlContext = new MLContext();
            var model = mlContext.Model.Load(modelPath, out var schema);
            engine = mlContext.Model.CreatePredictionEngine<StudentFeatures, GpaPrediction>(model);
        }

        public GpaPrediction Predict(StudentFeatures features)
        {
            var prediction = engine.Predict(features);

            // Compute AtRisk manually
            prediction.AtRisk = prediction.PredictedGpa < 2.0f;

            return prediction;
        }
    }
}
