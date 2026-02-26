using System;
using IndependentWork16.Interfaces;
using IndependentWork16.Implementations;
using IndependentWork16.Services;

namespace IndependentWork16
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAD EXAMPLE (SRP Violation) ===");
            var badProcessor = new WeatherForecastProcessor();
            badProcessor.ProcessWeather();

            Console.WriteLine("\n=== REFACTORED VERSION (SRP Applied) ===");

            IWeatherApiClient apiClient = new MockWeatherApiClient();
            IWeatherParser parser = new SimpleWeatherParser();
            IWeatherRepository repository = new InMemoryWeatherRepository();
            IWeatherDisplay display = new ConsoleWeatherDisplay();

            var service = new WeatherService(apiClient, parser, repository, display);
            service.ProcessWeather();
        }
    }
}