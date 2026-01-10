# Sample Data: Addresses for Testing

## Addresses
- Kroger, 1715 Howell Mill Rd NW, Atlanta, GA 30318
- North Springs, 7010 Peachtree Dunwoody Rd, Sandy Springs, GA 30328
- Arts Ctr, Atlanta, GA 30309

## Sample Response
    "routes": [
      {
        "legs": [
          {
            "steps": [
              {
                "travelMode": "WALK",
                "transitDetails": null,
                "distanceMeters": 0,
                "duration": "",
                "startLocation": null,
                "endLocation": null
              },
              {
                "travelMode": "TRANSIT",
                "transitDetails": {
                  "headsign": "North Springs",
                  "stopCount": 7,
                  "transitLine": {
                    "name": "Red",
                    "shortName": "",
                    "color": "#ce242b",
                    "vehicle": {
                      "type": "SUBWAY"
                    }
                  },
                  "departureStop": null,
                  "arrivalStop": null,
                  "departureTime": null,
                  "arrivalTime": null
                },
                "distanceMeters": 0,
                "duration": "",
                "startLocation": null,
                "endLocation": null
              },
              {
                "travelMode": "WALK",
                "transitDetails": null,
                "distanceMeters": 0,
                "duration": "",
                "startLocation": null,
                "endLocation": null
              },
              {
                "travelMode": "WALK",
                "transitDetails": null,
                "distanceMeters": 0,
                "duration": "",
                "startLocation": null,
                "endLocation": null
              }
            ],
            "distanceMeters": 0,
            "duration": "",
            "startLocation": null,
            "endLocation": null
          }
        ]
      }
    ]
  }