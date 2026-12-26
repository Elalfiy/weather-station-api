namespace WeatherStationApi.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public DateTime Time { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int CityId { get; set; }
        public City? City { get; set; }
    }
}
