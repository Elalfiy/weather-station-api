namespace WeatherStationApi.Models
{
    public class Reading
    {
        public int Id { get; set; }
        public DateTime Time { get; set; }
        public double Temperature { get; set; }
        public double? Humidity { get; set; }
        public double? WindSpeed { get; set; }
        public int StationId { get; set; }
        public Station? Station { get; set; }
    }
}
