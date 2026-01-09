# Project Plan: MikeTransit

## Objective
- Get transit directions from one address to another using Google Routes API
    - Switch from Directions API to Routes API
    - Update API call to use POST request to https://routes.googleapis.com/directions/v2:computeRoutes
    - Review and update response object mapping as needed
    - Consider internal and external models (Google Model vs Mine)

- Next: Get bike directions from one route to another
- Review Nearby API, get bikeable transit stops from location. 

## Tasks

### Transit Directions (Google Routes API)
- Refactor service to use Google Routes API (POST request, JSON body)
- Update endpoint and authentication as needed
- Update response mapping to match new API structure

### Bike Directions (Next Step)
- Research Google Maps Directions API for bike mode
- Define interface for HTTP GET call to Google Directions API (bike)
- Implement API controller method for bike directions
- Integrate bike and transit routing logic

## Notes
- All external data fetching will be via HTTP calls
- Focus on modular, testable code
- Document API endpoints and usage
