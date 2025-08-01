using InterviewProject.Application.Breweries.DTOs;
using InterviewProject.Application.Breweries.Enums;

namespace InterviewProject.Application.Breweries.Interfaces
{
    public interface IBreweryService
    {
        Task<List<BreweryDto>> GetGlobalBreweries();
        Task<List<BreweryDto>> GetSortByBreweries(
            SortBy sortBy, 
            string sortByNameValue,
            string sortByDistanceLatitude,
            string sortByDistanceLongitude,
            string sortByCityValue);
        Task<List<BreweryDto>> GetSearchByBreweries(string searchValue);
        Task<List<BreweryDto>> GetAutocompleteSearchBreweries(string autocompleteSearchValue);
    }
}
