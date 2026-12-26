using System.ComponentModel.DataAnnotations;

namespace WeatherStationApi.Dtos
{
    public class CityDto
    {
        [Required, StringLength(60, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(60)]
        public string Country { get; set; } = "Egypt";
    }

    public class StationDto
    {
        [Required, StringLength(60, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CityId { get; set; }
    }

    public class ReadingDto
    {
        [Range(-40, 60)]
        public double Temperature { get; set; }

        [Range(0, 100)]
        public double? Humidity { get; set; }

        [Range(0, 200)]
        public double? WindSpeed { get; set; }
    }

    public class ForecastDayDto
    {
        public DateTime Date { get; set; }

        [Range(-40, 60)]
        public double Min { get; set; }

        [Range(-40, 60)]
        public double Max { get; set; }

        [Required, StringLength(30)]
        public string Condition { get; set; } = string.Empty;
    }

    public class CurrentDto
    {
        public double? Temperature { get; set; }
        public double? Humidity { get; set; }
        public double? WindSpeed { get; set; }
        public string Feels { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
    }

    public class HourDto
    {
        public string Hour { get; set; } = string.Empty;
        public double Temperature { get; set; }
    }

    public class TodayDto
    {
        public double? Min { get; set; }
        public double? Max { get; set; }
        public double? Average { get; set; }
        public int Readings { get; set; }
    }
}
