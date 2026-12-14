using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class PlanetService : IPlanetService
    {
        private readonly HttpClientService _httpClientService;

        public PlanetService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Planet> GetAllPlanets()
        {
            var allPlanetsWithTheirMoons = new Collection<Planet>();

            var response = _httpClientService.Client
                .GetAsync(UriPath.GetAllPlanetsWithMoonsQueryParameters)
                .Result;

            //If the status code isn't 200-299, then the function returns an empty collection.
            if (!response.IsSuccessStatusCode)
            {
                Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                return allPlanetsWithTheirMoons;
            }

            var content = response.Content.ReadAsStringAsync().Result;

            //The JSON converter uses DTO's, that can be found in the DataTransferObjects folder, to deserialize the response content.
            var results = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(content);

            //The JSON converter can return a null object. 
            if (results == null) return allPlanetsWithTheirMoons;

            // Fetch moon details in pages and index them by API body id.
            var moonDetailsById = new Dictionary<string, MoonDto>(System.StringComparer.OrdinalIgnoreCase);
            var pageNumber = 1;
            Collection<MoonDto> pageBodies;
            do
            {
                var moonResponse = _httpClientService.Client
                    .GetAsync(UriPath.GetAllMoonsWithDetailsQueryParameters(pageNumber))
                    .Result;

                if (!moonResponse.IsSuccessStatusCode)
                {
                    Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{moonResponse.StatusCode} while loading moon details.");
                    break;
                }

                var moonContent = moonResponse.Content.ReadAsStringAsync().Result;
                var moonResults = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(moonContent);
                pageBodies = moonResults?.Bodies;
                if (pageBodies == null)
                {
                    break;
                }

                foreach (var moon in pageBodies)
                {
                    if (!string.IsNullOrWhiteSpace(moon.Id))
                    {
                        moonDetailsById[moon.Id] = moon;
                    }
                }

                pageNumber++;
            }
            while (pageBodies.Count == UriPath.MoonDetailsPageSize);

            // Join the bulk moon response to each planet's moon references by API body id.
            foreach (var planet in results.Bodies)
            {
                var domainPlanet = new Planet(planet);
                if (planet.Moons != null)
                {
                    var detailedMoons = new Collection<Moon>();
                    foreach (var moonReference in planet.Moons)
                    {
                        var moonId = moonReference.URLId;
                        detailedMoons.Add(moonDetailsById.TryGetValue(moonId, out var moonDetails)
                            ? new Moon(moonDetails)
                            : new Moon(moonReference));
                    }

                    domainPlanet.Moons = detailedMoons;
                }

                allPlanetsWithTheirMoons.Add(domainPlanet);
            }

            return allPlanetsWithTheirMoons;
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

            for (int i = 0; i < normalizedString.Length; i++)
            {
                char c = normalizedString[i];
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder
                .ToString()
                .Normalize(NormalizationForm.FormC);
        }
    }
}
