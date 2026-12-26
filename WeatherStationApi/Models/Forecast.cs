namespace WeatherStationApi.Models
{
    public class Forecast
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public string Condition { get; set; } = string.Empty;
        public int CityId { get; set; }
        public City? City { get; set; }
    }
}
