using WeatherStationApi.Data;
using WeatherStationApi.Dtos;
using WeatherStationApi.Models;
using WeatherStationApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WeatherStationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitiesController : ControllerBase
    {
        private readonly WeatherDbContext db;
        private readonly WeatherService weather;

        public CitiesController(WeatherDbContext db, WeatherService weather)
        {
            this.db = db;
            this.weather = weather;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cities = await db.Cities.OrderBy(c => c.Name).ToListAsync();
            var today = DateTime.Today;
            var forecasts = await db.Forecasts.Where(f => f.Date == today).ToListAsync();
            var result = new List<object>();
            foreach (var c in cities)
            {
                var now = await weather.CurrentAsync(c.Id);
                var f = forecasts.FirstOrDefault(x => x.CityId == c.Id);
                result.Add(new { c.Id, c.Name, c.Country, Current = now, Condition = f?.Condition ?? string.Empty, TodayMin = f?.Min, TodayMax = f?.Max });
            }
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var city = await db.Cities.FindAsync(id);
            if (city == null)
                return NotFound("City not found");
            var now = await weather.CurrentAsync(id);
            var (today, hours) = await weather.DayAsync(id);
            var forecast = await db.Forecasts.Where(f => f.CityId == id && f.Date >= DateTime.Today).OrderBy(f => f.Date).Take(7).ToListAsync();
            var since = DateTime.Now.AddHours(-24);
            var alerts = await db.Alerts.Where(a => a.CityId == id && a.Time >= since).OrderByDescending(a => a.Time).ToListAsync();
            return Ok(new
            {
                city.Id,
                city.Name,
                city.Country,
                Current = now,
                Today = today,
                Hours = hours,
                Forecast = forecast.Select(f => new { f.Date, f.Min, f.Max, f.Condition }),
                Alerts = alerts.Select(a => new { a.Time, a.Type, a.Message })
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(CityDto dto)
        {
            var name = dto.Name.Trim();
            var country = string.IsNullOrWhiteSpace(dto.Country) ? "Egypt" : dto.Country.Trim();
            if (await db.Cities.AnyAsync(c => c.Name == name && c.Country == country))
                return BadRequest("This city already exists");
            var city = new City { Name = name, Country = country };
            db.Cities.Add(city);
            await db.SaveChangesAsync();
            return Created($"/api/cities/{city.Id}", new { city.Id, city.Name, city.Country });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var city = await db.Cities.FindAsync(id);
            if (city == null)
                return NotFound("City not found");
            if (await db.Stations.AnyAsync(s => s.CityId == id))
                return BadRequest("Remove the stations of this city first");
            db.Cities.Remove(city);
            await db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/forecast")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetForecast(int id, List<ForecastDayDto> days)
        {
            try
            {
                await weather.SetForecastAsync(id, days);
                return Ok(new { Message = "Forecast saved", Days = days.Count });
            }
            catch (WeatherException ex)
            {
                return StatusCode(ex.Status, ex.Message);
            }
        }
    }
}
