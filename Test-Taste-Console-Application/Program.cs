using System;
using System.IO;
using System.Linq;
using System.Reflection;
using log4net;
using log4net.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Services;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var serviceCollection = new ServiceCollection();
                ConfigureServices(serviceCollection);
                RunServiceOperations(serviceCollection);
            }
            catch (Exception exception)
            {
                Logger.Instance.Error($"{LoggerMessage.ScreenOutputOperationFailed}{exception.Message}", exception);
                Console.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");
                Environment.ExitCode = 1;
            }
        }

        private static void RunServiceOperations(IServiceCollection serviceCollection)
        {
            var serviceProvider = serviceCollection.BuildServiceProvider();
            try
            {
                var moonService = serviceProvider.GetRequiredService<IMoonService>();
                var planetService = serviceProvider.GetRequiredService<IPlanetService>();
                var outputService = serviceProvider.GetRequiredService<IOutputService>();

                Console.WriteLine("Loading moon data...");
                var moons = moonService.GetAllMoons().ToArray();
                Console.WriteLine($"Loaded {moons.Length} moons.\n\n");

                Console.WriteLine("Loading planet data...");
                var planets = planetService.GetAllPlanets(moons).ToArray();
                Console.WriteLine($"Loaded {planets.Length} planets.\n\n");

                Console.WriteLine("Writing average moon temperatures...");
                outputService.OutputAllPlanetsAndTheirAverageMoonTemperatureToConsole(planets);
                Console.WriteLine("Writing average moon gravity...");
                outputService.OutputAllPlanetsAndTheirAverageMoonGravityToConsole(planets);
                Console.WriteLine("Writing moon masses...");
                outputService.OutputAllMoonsAndTheirMassToConsole(moons);
                Console.WriteLine("Writing planets and their moons...");
                outputService.OutputAllPlanetsAndTheirMoonsToConsole(planets);
                Console.WriteLine("Done.");
            }
            catch (Exception exception)
            {
                Logger.Instance.Error($"{LoggerMessage.ScreenOutputOperationFailed}{exception.Message}", exception);
                Console.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");
                System.Diagnostics.Debug.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");
                Environment.ExitCode = 1;
            }
            finally
            {
                serviceProvider.Dispose();
            }
        }

        private static void ConfigureServices(IServiceCollection serviceCollection)
        {
            //The function configures all the services.
            XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetEntryAssembly()),
                new FileInfo(ConfigurationFileName.Logger));

            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();
            var apiKey = configuration[HttpClientSettings.ApiKeyConfigurationKey];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    $"The Solar System API key is missing. Set the '{HttpClientSettings.ApiKeyConfigurationKey}' user secret.");
            }

            serviceCollection.AddHttpClient<HttpClientService>((_, client) =>
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(HttpClientSettings.BearerScheme, apiKey);
            });
            serviceCollection.AddTransient<SolarSystemApiClient>();
            serviceCollection.AddTransient<IPlanetService, PlanetService>();
            serviceCollection.AddTransient<IOutputService, ScreenOutputService>();
            serviceCollection.AddTransient<IMoonService, MoonService>();
        }
    }
}
