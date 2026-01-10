# Project Plan: MikeTransit

## Summary 
Goal is to help me select bike+tranist routes in Atlanta. 
Feature One: Provide one bike route option, one transit option. 
    E2E functional with Google and basic setup completed. 
Feature Two: Combine routes using nearby apis and a least distance alg or something

## Tasks

### Housekeeping (Post-Transit Directions)
- Add unit tests for RoutesService and RouteOptionsService
- Clean up model files (remove unused properties from RoutesApiResponse and related models)

### Bike Directions (Next Step)
- Research Google Maps Directions API for bike mode
- Define interface for HTTP GET call to Google Directions API (bike)
- Implement API controller method for bike directions
- Integrate bike and transit routing logic

### Other Things
- Review Nearby API, get bikeable transit stops from location. 
- Next: Get bike directions from one route to another

## Notes
- All external data fetching will be via HTTP calls
- Focus on modular, testable code
- Document API endpoints and usage
