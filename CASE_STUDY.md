# Case Study: Weather Stations

## The problem

A farming company has small weather stations in several cities. Each station shows the temperature on its own screen only,
so nobody sees all the cities in one place, and nobody is warned when it gets dangerously hot or windy.

## The solution

ESP32 stations send their readings over WiFi to one API. The API keeps the history, calculates the weather of each city
and makes alerts, and a mobile app shows everything.

## Main entities

- **City**: name and country
- **Station**: name, city, secret key and the last time it sent something
- **Reading**: time, temperature and (if the station has the sensors) humidity and wind speed
- **Forecast**: a day of a city with min, max and condition
- **Alert**: heat or storm warning for a city

## Rules

1. A reading is accepted only with a valid station key. A new key makes the old one stop working.
2. Values outside real ranges are refused, and a station can't send more than one reading every 30 seconds.
3. The current weather uses only readings from the last 2 hours, one (the latest) from each station of the city.
4. 40 C or more makes a heat alert, and wind of 60 km/h or more makes a storm alert.
5. Forecasts are from today to 6 days ahead, one per day, and the min can't be higher than the max. Saving a day again replaces it.
6. A city with stations can't be deleted. Only the admin manages cities, stations and forecasts.

## Tested

All the rules above are covered by API tests: public pages, station keys, ranges, the 30 second limit, alerts,
new stations and keys, forecasts and permissions (55 checks).
