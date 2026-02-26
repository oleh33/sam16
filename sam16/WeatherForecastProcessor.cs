using System;

namespace IndependentWork16
{
    // BAD CLASS (Violates SRP)
    public class WeatherForecastProcessor
    {
        public void ProcessWeather()
        {
            Console.WriteLine("Getting data from API...");
            string rawData = "{ temp:25, city:'Rivne' }";

            Console.WriteLine("Parsing data...");
            string parsedData = "Temperature: 25°C in Rivne";

            Console.WriteLine("Saving to database...");
            Console.WriteLine("Data saved.");

            Console.WriteLine("Displaying forecast...");
            Console.WriteLine(parsedData);
        }
    }
}