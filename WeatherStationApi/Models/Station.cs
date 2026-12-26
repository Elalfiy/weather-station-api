namespace WeatherStationApi.Models
{
    public class Station
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public DateTime? LastSeen { get; set; }
        public int CityId { get; set; }
        public City? City { get; set; }
        public ICollection<Reading> Readings { get; set; } = new List<Reading>();
    }
}
