- Find all bus/transit stops within x miles of a location

Postman:
header X-Goog-Api-Key
{
    "includedTypes": ["train_station","bus_station","subway_station","transit_station"],
    "maxResultCount": 10,
    "locationRestriction": {
    "circle": {
      "center": {
        "latitude": 37.7937,
        "longitude": -122.3965},
      "radius": 500.0
    }
  }
https://developers.google.com/maps/documentation/places/web-service/nearby-search
https://www.latlong.net/
3655 Brookside Parkway Alpharetta, GA 30022


- Everything Else 
