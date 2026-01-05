# Project Plan: MikeTransit

## Objective
- Get transit directions from one address to another using Google APIs
- Next: Get bike directions from one route to another

## Tasks

### Transit Directions (Google API)
- Research Google Maps Directions API for transit mode
- Register and obtain Google API key
- Design a simple API controller to handle transit direction requests
- Define interface for HTTP GET call to Google Directions API (transit)
- Implement API controller method for transit directions
- Parse and return relevant transit route data
- Test API with sample addresses

### Bike Directions (Next Step)
- Research Google Maps Directions API for bike mode
- Define interface for HTTP GET call to Google Directions API (bike)
- Implement API controller method for bike directions
- Integrate bike and transit routing logic

## Notes
- All external data fetching will be via HTTP calls
- Focus on modular, testable code
- Document API endpoints and usage
