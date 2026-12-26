namespace WeatherStationApi.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = "Egypt";
        public ICollection<Station> Stations { get; set; } = new List<Station>();
        public ICollection<Forecast> Forecasts { get; set; } = new List<Forecast>();
        public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    }
}
