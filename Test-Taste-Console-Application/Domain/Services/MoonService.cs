using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public class MoonService : IMoonService
    {
        private readonly HttpClientService _httpClientService;


        public MoonService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Moon> GetAllMoons()
        {
            var allMoons = new Collection<Moon>();
            var pageNumber = 1;
            Collection<MoonDto> pageBodies;

            do
            {
                var response = _httpClientService.Client
                    .GetAsync(UriPath.GetAllMoonsWithDetailsQueryParameters(pageNumber))
                    .Result;

                if (!response.IsSuccessStatusCode)
                {
                    Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                    break;
                }

                var content = response.Content.ReadAsStringAsync().Result;
                var results = JsonConvert.DeserializeObject<JsonResult<MoonDto>>(content);
                pageBodies = results?.Bodies;

                if (pageBodies == null)
                {
                    break;
                }

                foreach (var moonDto in pageBodies)
                {
                    allMoons.Add(new Moon(moonDto));
                }

                pageNumber++;
            }
            while (pageBodies.Count == UriPath.MoonDetailsPageSize);

            return allMoons;
        }
    }
}
