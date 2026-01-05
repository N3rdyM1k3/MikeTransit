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

## Notes
- You must enable billing and the Directions API in your Google Cloud Console.
- The API response is JSON and includes routes, legs, steps, and transit details.
- Always secure your API key and restrict its usage.
