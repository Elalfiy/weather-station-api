using System.Security.Cryptography;
using WeatherStationApi.Data;
using WeatherStationApi.Dtos;
using WeatherStationApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WeatherStationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class StationsController : ControllerBase
    {
        private readonly WeatherDbContext db;

        public StationsController(WeatherDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await db.Stations.Include(s => s.City).OrderBy(s => s.Name).ToListAsync();
            var now = DateTime.Now;
            return Ok(list.Select(s => new
            {
                s.Id,
                s.Name,
                City = s.City!.Name,
                s.LastSeen,
                Online = s.LastSeen != null && (now - s.LastSeen.Value).TotalMinutes <= 10
            }));
        }

        [HttpPost]
        public async Task<IActionResult> Add(StationDto dto)
        {
            if (!await db.Cities.AnyAsync(c => c.Id == dto.CityId))
                return BadRequest("City not found");
            var station = new Station
            {
                Name = dto.Name.Trim(),
                CityId = dto.CityId,
                ApiKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLower()
            };
            db.Stations.Add(station);
            await db.SaveChangesAsync();
            return Created($"/api/stations/{station.Id}", new { station.Id, station.Name, station.ApiKey });
        }

        [HttpPost("{id}/new-key")]
        public async Task<IActionResult> NewKey(int id)
        {
            var station = await db.Stations.FindAsync(id);
            if (station == null)
                return NotFound("Station not found");
            station.ApiKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLower();
            await db.SaveChangesAsync();
            return Ok(new { station.Id, station.ApiKey });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var station = await db.Stations.FindAsync(id);
            if (station == null)
                return NotFound("Station not found");
            db.Stations.Remove(station);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
