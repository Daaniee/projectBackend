using Microsoft.ML;

namespace projectbackend.ML
{
    public class Trainer
    {
        private readonly MLContext mlContext;

        public Trainer()
        {
            mlContext = new MLContext();
        }

        public void Train(string dataPath, string modelPath)
        {
            var data = mlContext.Data.LoadFromTextFile<StudentFeatures>(
                dataPath, hasHeader: true, separatorChar: ',');

            var pipeline = mlContext.Transforms.Concatenate("Features",
                    nameof(StudentFeatures.AvgPreviousLevels),
                    nameof(StudentFeatures.GPATrend),
                    nameof(StudentFeatures.FailedSemesters))
                .Append(mlContext.Regression.Trainers.FastTree(labelColumnName: "Label"));

            var model = pipeline.Fit(data);
            mlContext.Model.Save(model, data.Schema, modelPath);
        }
    }
}
