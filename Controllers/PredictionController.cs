using Microsoft.AspNetCore.Mvc;
using projectbackend.Services;
using projectbackend.ML;

namespace projectbackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionController : ControllerBase
    {
        private readonly GpaService _gpaService;
        private readonly Predictor _predictor;

        public PredictionController(GpaService gpaService)
        {
            _gpaService = gpaService;
            _predictor = new Predictor("Models/model.zip"); // path to trained model
        }

        [HttpPost("predict/{targetLevel}/{studentId}")]
        public IActionResult Predict(int targetLevel, int studentId)
        {
            var features = _gpaService.BuildFeatures(studentId, targetLevel);

            if (features == null)
                return BadRequest("No GPA records found for previous levels.");

            var prediction = _predictor.Predict(features);

            return Ok(new {
                TargetLevel = targetLevel,
                PredictedGpa = prediction.PredictedGpa,
                AtRisk = prediction.AtRisk
            });
        }
    }
}
