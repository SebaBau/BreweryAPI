using API_Interview_Project;
using InterviewProject.Application.Breweries.DTOs;
using InterviewProject.Application.Breweries.Enums;
using InterviewProject.Application.Breweries.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InterviewProject.API.Endpoints
{
    public static class BreweryEndpoints
    {
        public static void MapBreweryEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/Breweries", async (
                [FromServices] IBreweryService breweryService,
                [FromQuery] SearchType searchType = SearchType.None,
                [FromQuery] SortBy sortBy = SortBy.None,
                [FromQuery] string sortByNameValue = "",
                [FromQuery] string sortByDistanceLatitude = "",
                [FromQuery] string sortByDistanceLongitude = "",
                [FromQuery] string sortByCityValue = "",
                [FromQuery] string searchValue = "",
                [FromQuery] string autocompleteSearchValue = "") =>
            {
                HttpResponseMessage apiResponse = new HttpResponseMessage();
                List<BreweryDto> response = searchType switch
                {
                    SearchType.None => await breweryService.GetGlobalBreweries(),
                    SearchType.SortBy => await breweryService.GetSortByBreweries(
                            sortBy,
                            sortByNameValue,
                            sortByDistanceLatitude,
                            sortByDistanceLongitude,
                            sortByCityValue),
                    SearchType.SearchBy => await breweryService.GetSearchByBreweries(searchValue),
                    SearchType.Autocomplete => await breweryService.GetAutocompleteSearchBreweries(autocompleteSearchValue)
                };

                return Results.Ok(response);
            })
                .RequireAuthorization()
                .MapToApiVersion(1)
                .WithOpenApi();
        }
    }
}
