using System.Collections.Generic;
using System.Collections.ObjectModel;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class MoonService : IMoonService
    {
        private readonly SolarSystemApiClient _apiClient;

        public MoonService(SolarSystemApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public IEnumerable<Moon> GetAllMoons()
        {
            var allMoons = new Collection<Moon>();
            foreach (var moonDto in _apiClient.GetMoonData())
            {
                allMoons.Add(new Moon(moonDto));
            }

            return allMoons;
        }
    }
}
