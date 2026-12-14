using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using Newtonsoft.Json;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <summary>
    /// Handles HTTP requests and deserializes the Solar System API responses.
    /// </summary>
    public class SolarSystemApiClient
    {
        private readonly HttpClient _client;

        public SolarSystemApiClient(HttpClientService httpClientService)
        {
            _client = httpClientService.Client;
        }

        public Collection<PlanetDto> GetPlanetData()
        {
            using (var response = _client.GetAsync(UriPath.GetAllPlanetsWithMoonsQueryParameters)
                       .GetAwaiter().GetResult())
            {
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"Loading planets failed with HTTP status {(int)response.StatusCode} ({response.StatusCode}).");
                }

                var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                var result = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(content);
                if (result?.Bodies == null)
                {
                    throw new InvalidDataException("The Solar System API returned no planet body list.");
                }

                return result.Bodies;
            }
        }

        public Collection<MoonDto> GetMoonData()
        {
            var moons = new Collection<MoonDto>();
            var pageNumber = 1;
            Collection<MoonDto> pageBodies;

            do
            {
                using (var response = _client.GetAsync(
                           UriPath.GetAllMoonsWithDetailsQueryParameters(pageNumber))
                       .GetAwaiter().GetResult())
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new HttpRequestException(
                            $"Loading moon data page {pageNumber} failed with HTTP status " +
                            $"{(int)response.StatusCode} ({response.StatusCode}).");
                    }

                    var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    var result = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(content);
                    pageBodies = result?.Bodies;
                    if (pageBodies == null)
                    {
                        throw new InvalidDataException(
                            $"The Solar System API returned no moon list for page {pageNumber}.");
                    }

                    foreach (var moon in pageBodies)
                    {
                        moons.Add(moon);
                    }
                }

                pageNumber++;
            }
            while (pageBodies.Count == UriPath.MoonDetailsPageSize);

            return moons;
        }
    }
}
