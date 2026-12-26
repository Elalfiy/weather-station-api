using WeatherStationApi.Models;

namespace WeatherStationApi.Data
{
    public static class SeedData
    {
        public static void Add(WeatherDbContext db)
        {
            if (db.Users.Any())
                return;

            db.Users.Add(new AppUser { FullName = "Youssef Elalfy", Email = "youssefelalfiy1@gmail.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), Role = "Admin" });

            var cities = new[]
            {
                (Name: "Cairo", Base: 19.0, Swing: 6.0, Humidity: 45.0, Wind: 12.0, Key: "cairo-station-key-0001"),
                (Name: "Alexandria", Base: 17.0, Swing: 4.0, Humidity: 65.0, Wind: 22.0, Key: "alex-station-key-0002"),
                (Name: "6th of October", Base: 18.0, Swing: 7.0, Humidity: 40.0, Wind: 15.0, Key: "october-station-key-0003"),
                (Name: "Aswan", Base: 24.0, Swing: 8.0, Humidity: 20.0, Wind: 10.0, Key: "aswan-station-key-0004")
            };

            var now = DateTime.Now;
            var start = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddHours(-23);
            var conditions = new[] { "Sunny", "Partly cloudy", "Sunny", "Cloudy", "Sunny" };

            foreach (var c in cities)
            {
                var city = new City { Name = c.Name };
                var station = new Station { Name = $"{c.Name} station 1", ApiKey = c.Key, City = city, LastSeen = start.AddHours(23) };
                db.Cities.Add(city);
                db.Stations.Add(station);

                for (int h = 0; h < 24; h++)
                {
                    var time = start.AddHours(h);
                    var wave = Math.Sin((time.Hour - 9) / 24.0 * 2 * Math.PI);
                    db.Readings.Add(new Reading
                    {
                        Station = station,
                        Time = time,
                        Temperature = Math.Round(c.Base + c.Swing * wave, 1),
                        Humidity = Math.Round(c.Humidity - 10 * wave, 0),
                        WindSpeed = Math.Round(c.Wind + 4 * Math.Cos(h / 3.0), 1)
                    });
                }

                for (int d = 0; d < 5; d++)
                {
                    db.Forecasts.Add(new Forecast
                    {
                        City = city,
                        Date = now.Date.AddDays(d),
                        Min = Math.Round(c.Base - c.Swing + d % 2, 0),
                        Max = Math.Round(c.Base + c.Swing + (d % 3) - 1, 0),
                        Condition = conditions[(d + c.Name.Length) % conditions.Length]
                    });
                }
            }

            db.SaveChanges();
        }
    }
}
