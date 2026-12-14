using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Test_Taste_Console_Application.Domain.DataTransferObjects;

namespace Test_Taste_Console_Application.Domain.Objects
{
    public class Planet
    {
        public string Id { get; set; }
        public float SemiMajorAxis { get; set; }
        public ICollection<Moon> Moons { get; set; }
        public double? AverageMoonGravity
        {
            get
            {
                var gravities = Moons?
                    .Select(moon => moon.SurfaceGravity)
                    .Where(gravity => gravity.HasValue)
                    .Select(gravity => (double)gravity.Value)
                    .ToArray();

                return gravities == null || gravities.Length == 0
                    ? (double?)null
                    : gravities.Average();
            }
        }

        public double? AverageMoonTemperature
        {
            get
            {
                var temperatures = Moons?
                    .Select(moon => moon.AverageTemperature)
                    .Where(temperature => temperature.HasValue)
                    .Select(temperature => (double)temperature.Value)
                    .ToArray();

                return temperatures == null || temperatures.Length == 0
                    ? (double?)null
                    : temperatures.Average();
            }
        }

        public Planet(PlanetDto planetDto)
        {
            Id = planetDto.Id;
            SemiMajorAxis = planetDto.SemiMajorAxis;
            Moons = new Collection<Moon>();
            if(planetDto.Moons != null)
            {
                foreach (MoonDto moonDto in planetDto.Moons)
                {
                    Moons.Add(new Moon(moonDto));
                }
            }
        }

        public Boolean HasMoons()
        {
            return (Moons != null && Moons.Count > 0);
        }
    }
}
