# Weather Station API

ASP.NET Core Web API that collects readings from ESP32 weather stations and serves the weather of every city.
The mobile app is [weather-app-flutter](https://github.com/Elalfiy/weather-app-flutter) and the station code is project 11 in [esp32-iot-series](https://github.com/Elalfiy/esp32-iot-series).

**Built with:** C#, ASP.NET Core 8 Web API, Entity Framework Core, SQL Server, JWT, Swagger

## What it does

- Every station has its own secret key and sends `POST /api/readings` with the header `X-Station-Key`
- Readings are checked (temperature -40 to 60 C, humidity 0 to 100 %, wind 0 to 200 km/h) and a station can send one reading every 30 seconds at most
- The current weather of a city is the latest reading of each of its stations in the last 2 hours
- City page: current temperature, humidity, wind and how it feels, today's min, max and average, the last 24 hours hour by hour, the forecast and the alerts
- Alerts are made by themselves: heat from 40 C and storm from 60 km/h wind
- The admin adds cities and stations, makes a new key for a station, and writes the forecast for up to 7 days
- Stations list shows which station is online (sent something in the last 10 minutes)

## How to run

1. Open `WeatherStationApi.sln` in Visual Studio and run it
2. On the first run it creates the database `WeatherStationDb` on `(localdb)\MSSQLLocalDB` with 4 cities, a station in each one, 24 hours of readings and a 5 day forecast
3. Swagger opens on `http://localhost:5160/swagger`

You can also make the tables yourself with `database/create.sql`.

## Test accounts

| Who | Value |
|---|---|
| Admin | youssefelalfiy1@gmail.com / 123456 |
| Station key (Cairo) | `cairo-station-key-0001` |

To send a reading from any terminal:

```
curl -X POST http://localhost:5160/api/readings -H "Content-Type: application/json" -H "X-Station-Key: cairo-station-key-0001" -d "{\"temperature\": 24.5, \"humidity\": 40}"
```

## Endpoints

| Method | Endpoint | Who |
|---|---|---|
| GET | /api/cities, /api/cities/{id} | Everyone |
| POST | /api/readings | A station (X-Station-Key) |
| POST | /api/auth/login | Everyone |
| POST, DELETE | /api/cities | Admin |
| PUT | /api/cities/{id}/forecast | Admin |
| GET, POST, DELETE | /api/stations | Admin |
| POST | /api/stations/{id}/new-key | Admin |

The scenario and the rules are in [CASE_STUDY.md](CASE_STUDY.md).
