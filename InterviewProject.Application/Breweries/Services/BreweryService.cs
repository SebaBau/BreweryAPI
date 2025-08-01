using InterviewProject.Application.Breweries.DTOs;
using InterviewProject.Application.Breweries.Enums;
using InterviewProject.Application.Breweries.Exceptions;
using InterviewProject.Application.Breweries.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace InterviewProject.Application.Breweries.Services
{
    public class BreweryService : IBreweryService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly HttpClient _httpClient;

        public BreweryService(
            IMemoryCache memoryCache,
            HttpClient httpClient)
        {
            _memoryCache = memoryCache;
            _httpClient = httpClient;

            httpClient.BaseAddress = new Uri("https://api.openbrewerydb.org");
        }

        public async Task<List<BreweryDto>> GetGlobalBreweries()
        {
            if (_memoryCache.TryGetValue("Global", out List<BreweryDto> cachedBreweries))
                return cachedBreweries;

            var response = await _httpClient.GetAsync("/v1/breweries");
            var content = await response.Content.ReadAsStringAsync();
            var breweries = JsonSerializer.Deserialize<List<BreweryDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            _memoryCache.Set("Global", breweries, TimeSpan.FromMinutes(10));

            return breweries;
        }

        public async Task<List<BreweryDto>> GetSortByBreweries(
            SortBy sortBy,
            string sortByNameValue,
            string sortByDistanceLatitude,
            string sortByDistanceLongitude,
            string sortByCityValue)
        {
            HttpResponseMessage apiResponse = null;
            string content;
            List<BreweryDto> response = new();

            string sortByValue;
            
            switch (sortBy)
            {
                case SortBy.Name:
                    if (string.IsNullOrEmpty(sortByNameValue))
                        throw new EmptySortByNameValueException();

                    sortByValue = sortByNameValue.Replace(" ", "_");

                    if (_memoryCache.TryGetValue($"by_name={sortByValue}", out List<BreweryDto> cachedSortedByNameBreweries))
                        return cachedSortedByNameBreweries;

                    apiResponse = await _httpClient.GetAsync($"/v1/breweries?by_name={sortByValue}");
                    content = await apiResponse.Content.ReadAsStringAsync();
                    response = JsonSerializer.Deserialize<List<BreweryDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    _memoryCache.Set($"by_name={sortByValue}", response, TimeSpan.FromMinutes(10));

                    break;
                case SortBy.Distance:
                    double.TryParse(sortByDistanceLatitude, out double latitude);
                    if (latitude == 0)
                        throw new EmptySortByDistanceLatitudeException();

                    double.TryParse(sortByDistanceLongitude, out double longitude);
                    if (longitude == 0)
                        throw new EmptySortByDistanceLongitudeException();

                    if (_memoryCache.TryGetValue($"by_dist={sortByDistanceLatitude.ToString()},{sortByDistanceLongitude.ToString()}", out List<BreweryDto> cachedSortedByDistanceBreweries))
                        return cachedSortedByDistanceBreweries;

                    apiResponse = await _httpClient.GetAsync($"/v1/breweries?by_dist={sortByDistanceLatitude.ToString()},{sortByDistanceLongitude.ToString()}");
                    content = await apiResponse.Content.ReadAsStringAsync();
                    response = JsonSerializer.Deserialize<List<BreweryDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    _memoryCache.Set($"by_dist={sortByDistanceLatitude.ToString()},{sortByDistanceLongitude.ToString()}", response, TimeSpan.FromMinutes(10));
                    
                    break;
                case SortBy.City:
                    if (string.IsNullOrEmpty(sortByCityValue))
                        throw new EmptySortByNameValueException();

                    sortByValue = sortByCityValue.Replace(" ", "_");

                    if (_memoryCache.TryGetValue($"by_city={sortByValue}", out List<BreweryDto> cachedSortedByCityBreweries))
                        return cachedSortedByCityBreweries;

                    apiResponse = await _httpClient.GetAsync($"/v1/breweries?by_city={sortByValue}");
                    content = await apiResponse.Content.ReadAsStringAsync();
                    response = JsonSerializer.Deserialize<List<BreweryDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    _memoryCache.Set($"by_city={sortByValue}", response, TimeSpan.FromMinutes(10));
                    
                    break;
            }

            return response;
        }

        public async Task<List<BreweryDto>> GetSearchByBreweries(string searchValue)
        {
            if (string.IsNullOrEmpty(searchValue))
                throw new EmptySearchValueException();

            var replacedValue = searchValue.Replace(" ", "_");

            if (_memoryCache.TryGetValue($"search?query={replacedValue}", out List<BreweryDto> cachedSearchedBreweries))
                return cachedSearchedBreweries;

            var apiResponse = await _httpClient.GetAsync($"search?query={replacedValue}");
            var content = await apiResponse.Content.ReadAsStringAsync();
            var response = JsonSerializer.Deserialize<List<BreweryDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            _memoryCache.Set($"search?query={replacedValue}", response, TimeSpan.FromMinutes(10));

            return response;
        }

        public async Task<List<BreweryDto>> GetAutocompleteSearchBreweries(string autocompleteSearchValue)
        {
            if (string.IsNullOrEmpty(autocompleteSearchValue))
                throw new EmptySearchValueException();

            var replacedValue = autocompleteSearchValue.Replace(" ", "_");

            if (_memoryCache.TryGetValue($"search?query={replacedValue}", out List<BreweryDto> cachedAutocompleteSearchedBreweries))
                return cachedAutocompleteSearchedBreweries;

            var apiResponse = await _httpClient.GetAsync($"autocomplete?query={replacedValue}");
            var content = await apiResponse.Content.ReadAsStringAsync();
            var response = JsonSerializer.Deserialize<List<BreweryDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            _memoryCache.Set($"autocomplete?query={replacedValue}", response, TimeSpan.FromMinutes(10));

            return response;
        }
    }
}
