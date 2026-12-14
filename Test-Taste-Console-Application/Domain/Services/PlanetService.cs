using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class PlanetService : IPlanetService
    {
        private readonly SolarSystemApiClient _apiClient;

        public PlanetService(SolarSystemApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public IEnumerable<Planet> GetAllPlanets(IEnumerable<Moon> allMoons)
        {
            var allPlanetsWithTheirMoons = new Collection<Planet>();
            if (allMoons == null)
            {
                throw new System.ArgumentNullException(nameof(allMoons));
            }

            var moonDetailsById = allMoons
                .Where(moon => !string.IsNullOrWhiteSpace(moon.Id))
                .ToDictionary(moon => moon.Id, System.StringComparer.OrdinalIgnoreCase);

            foreach (var planetDto in _apiClient.GetPlanetData())
            {
                var planet = new Planet(planetDto);
                if (planetDto.Moons != null)
                {
                    var detailedMoons = new Collection<Moon>();
                    foreach (var moonReference in planetDto.Moons)
                    {
                        var moonId = string.IsNullOrWhiteSpace(moonReference.Rel)
                            ? moonReference.Id
                            : moonReference.URLId;
                        detailedMoons.Add(moonId != null && moonDetailsById.TryGetValue(moonId, out var moon)
                            ? moon
                            : new Moon(moonReference));
                    }

                    planet.Moons = detailedMoons;
                }

                allPlanetsWithTheirMoons.Add(planet);
            }

            return allPlanetsWithTheirMoons;
        }
    }
}
