using WeatherStationApi.Data;
using WeatherStationApi.Dtos;
using WeatherStationApi.Models;
using Microsoft.EntityFrameworkCore;

namespace WeatherStationApi.Services
{
    public class WeatherException : Exception
    {
        public int Status { get; }

        public WeatherException(string message, int status = 400) : base(message)
        {
            Status = status;
        }
    }

    public class WeatherService
    {
        public const int MinSecondsBetweenReadings = 30;
        public const double HeatLimit = 40;
        public const double StormLimit = 60;
        private readonly WeatherDbContext db;

        public WeatherService(WeatherDbContext db)
        {
            this.db = db;
        }

        public static string Feels(double? temperature)
        {
            if (temperature == null) return "No data";
            if (temperature >= 35) return "Very hot";
            if (temperature >= 28) return "Hot";
            if (temperature >= 20) return "Warm";
            if (temperature >= 12) return "Mild";
            return "Cold";
        }

        public async Task<CurrentDto> CurrentAsync(int cityId)
        {
            var since = DateTime.Now.AddHours(-2);
            var recent = await db.Readings
                .Where(r => r.Station!.CityId == cityId && r.Time >= since)
                .ToListAsync();
            var latest = recent
                .GroupBy(r => r.StationId)
                .Select(g => g.OrderByDescending(r => r.Time).First())
                .ToList();
            if (latest.Count == 0)
                return new CurrentDto { Feels = Feels(null) };

            var temp = Math.Round(latest.Average(r => r.Temperature), 1);
            var hum = latest.Where(r => r.Humidity != null).Select(r => r.Humidity!.Value).ToList();
            var wind = latest.Where(r => r.WindSpeed != null).Select(r => r.WindSpeed!.Value).ToList();
            return new CurrentDto
            {
                Temperature = temp,
                Humidity = hum.Count == 0 ? null : Math.Round(hum.Average(), 0),
                WindSpeed = wind.Count == 0 ? null : Math.Round(wind.Average(), 1),
                Feels = Feels(temp),
                UpdatedAt = latest.Max(r => r.Time)
            };
        }

        public async Task<(TodayDto Today, List<HourDto> Hours)> DayAsync(int cityId)
        {
            var since = DateTime.Now.AddHours(-24);
            var readings = await db.Readings.Where(r => r.Station!.CityId == cityId && r.Time >= since).ToListAsync();
            var todays = readings.Where(r => r.Time.Date == DateTime.Today).ToList();
            var today = new TodayDto
            {
                Readings = todays.Count,
                Min = todays.Count == 0 ? null : todays.Min(r => r.Temperature),
                Max = todays.Count == 0 ? null : todays.Max(r => r.Temperature),
                Average = todays.Count == 0 ? null : Math.Round(todays.Average(r => r.Temperature), 1)
            };
            var hours = readings
                .GroupBy(r => new DateTime(r.Time.Year, r.Time.Month, r.Time.Day, r.Time.Hour, 0, 0))
                .OrderBy(g => g.Key)
                .Select(g => new HourDto { Hour = g.Key.ToString("HH:00"), Temperature = Math.Round(g.Average(r => r.Temperature), 1) })
                .ToList();
            return (today, hours);
        }

        public async Task<Reading> AddReadingAsync(string? apiKey, ReadingDto dto)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new WeatherException("The station key is missing", 401);
            var station = await db.Stations.Include(s => s.City).FirstOrDefaultAsync(s => s.ApiKey == apiKey)
                ?? throw new WeatherException("Unknown station key", 401);

            var now = DateTime.Now;
            if (station.LastSeen != null && (now - station.LastSeen.Value).TotalSeconds < MinSecondsBetweenReadings)
                throw new WeatherException($"Send one reading every {MinSecondsBetweenReadings} seconds at most", 429);

            var reading = new Reading
            {
                StationId = station.Id,
                Time = now,
                Temperature = Math.Round(dto.Temperature, 1),
                Humidity = dto.Humidity == null ? null : Math.Round(dto.Humidity.Value, 0),
                WindSpeed = dto.WindSpeed == null ? null : Math.Round(dto.WindSpeed.Value, 1)
            };
            db.Readings.Add(reading);
            station.LastSeen = now;

            if (reading.Temperature >= HeatLimit)
                db.Alerts.Add(new Alert { CityId = station.CityId, Time = now, Type = "Heat", Message = $"Very high temperature in {station.City!.Name}: {reading.Temperature} C" });
            if (reading.WindSpeed >= StormLimit)
                db.Alerts.Add(new Alert { CityId = station.CityId, Time = now, Type = "Storm", Message = $"Strong wind in {station.City!.Name}: {reading.WindSpeed} km/h" });

            await db.SaveChangesAsync();
            return reading;
        }

        public async Task SetForecastAsync(int cityId, List<ForecastDayDto> days)
        {
            if (!await db.Cities.AnyAsync(c => c.Id == cityId))
                throw new WeatherException("City not found", 404);
            if (days.Count == 0 || days.Count > 7)
                throw new WeatherException("Send between 1 and 7 days");
            if (days.Select(d => d.Date.Date).Distinct().Count() != days.Count)
                throw new WeatherException("Every day can appear once");
            foreach (var d in days)
            {
                if (d.Date.Date < DateTime.Today || d.Date.Date > DateTime.Today.AddDays(6))
                    throw new WeatherException("Forecast days must be from today to 6 days ahead");
                if (d.Min > d.Max)
                    throw new WeatherException($"Min is higher than max on {d.Date:yyyy-MM-dd}");
            }

            var dates = days.Select(d => d.Date.Date).ToList();
            var old = await db.Forecasts.Where(f => f.CityId == cityId && dates.Contains(f.Date)).ToListAsync();
            db.Forecasts.RemoveRange(old);
            foreach (var d in days)
                db.Forecasts.Add(new Forecast { CityId = cityId, Date = d.Date.Date, Min = d.Min, Max = d.Max, Condition = d.Condition.Trim() });
            await db.SaveChangesAsync();
        }
    }
}
