# Google Directions API: Basic Transit Directions Example

## Overview
The Google Directions API allows you to request directions between locations, including transit (public transportation) options. You need an API key with access to the Directions API.

## Example HTTP Request
```
GET https://maps.googleapis.com/maps/api/directions/json?origin=ADDRESS_1&destination=ADDRESS_2&mode=transit&key=YOUR_API_KEY
```
- `origin`: The starting address or coordinates
- `destination`: The ending address or coordinates
- `mode=transit`: Requests public transit directions
- `key`: Your Google API key

## Sample Request
```
GET https://maps.googleapis.com/maps/api/directions/json?origin=Peachtree+Center+Atlanta,GA&destination=Midtown+Atlanta,GA&mode=transit&key=YOUR_API_KEY
```

## Sample C# (HttpClient) Usage
```csharp
using System.Net.Http;
using System.Threading.Tasks;

public async Task<string> GetTransitDirections(string from, string to, string apiKey)
{
    var url = $"https://maps.googleapis.com/maps/api/directions/json?origin={Uri.EscapeDataString(from)}&destination={Uri.EscapeDataString(to)}&mode=transit&key={apiKey}";
    using var client = new HttpClient();
    var response = await client.GetAsync(url);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync();
}
```


## What the API Returns (Transit)
When you request directions with `mode=transit`, the Google Directions API returns a JSON object with the following key fields:

- `routes`: An array of possible routes. Each route contains:
    - `legs`: Each leg represents a section of the journey (usually one leg for point-to-point). Contains:
        - `steps`: Each step is a segment of travel (e.g., walk to stop, board bus, transfer). For transit, steps may include:
            - `travel_mode`: e.g., WALKING, TRANSIT
            - `transit_details`: Only present for steps with `travel_mode` TRANSIT. Includes:
                - `line`: Transit line info (name, short_name, color, vehicle type)
                - `departure_stop` and `arrival_stop`: Names and locations
                - `departure_time` and `arrival_time`: Times for the transit segment
                - `num_stops`: Number of stops on this segment
                - `headsign`: Direction of the vehicle
        - `duration`, `distance`, `start_address`, `end_address`
    - `summary`: Short description of the route
- `status`: Status of the request (e.g., OK, ZERO_RESULTS)

### Example: Transit Step (JSON excerpt)
```json
{
    "travel_mode": "TRANSIT",
    "transit_details": {
        "line": {
            "short_name": "Red Line",
            "vehicle": { "type": "SUBWAY" }
        },
        "departure_stop": { "name": "Peachtree Center" },
        "arrival_stop": { "name": "Midtown" },
        "departure_time": { "text": "8:15am" },
        "arrival_time": { "text": "8:25am" },
        "num_stops": 3,
        "headsign": "North Springs"
    }
}
```

## Notes
- You must enable billing and the Directions API in your Google Cloud Console.
- The API response is JSON and includes routes, legs, steps, and transit details (see above).
- Always secure your API key and restrict its usage.
