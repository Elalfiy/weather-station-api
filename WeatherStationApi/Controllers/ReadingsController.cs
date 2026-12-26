using WeatherStationApi.Dtos;
using WeatherStationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace WeatherStationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReadingsController : ControllerBase
    {
        private readonly WeatherService weather;

        public ReadingsController(WeatherService weather)
        {
            this.weather = weather;
        }

        [HttpPost]
        public async Task<IActionResult> Add(ReadingDto dto)
        {
            try
            {
                var key = Request.Headers["X-Station-Key"].FirstOrDefault();
                var r = await weather.AddReadingAsync(key, dto);
                return Created($"/api/readings/{r.Id}", new { r.Id, r.Time, r.Temperature, r.Humidity, r.WindSpeed });
            }
            catch (WeatherException ex)
            {
                return StatusCode(ex.Status, ex.Message);
            }
        }
    }
}
