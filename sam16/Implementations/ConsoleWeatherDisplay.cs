using System;
using IndependentWork16.Interfaces;

namespace IndependentWork16.Implementations
{
    public class ConsoleWeatherDisplay : IWeatherDisplay
    {
        public void Show(string parsedData)
        {
            Console.WriteLine("Displaying forecast:");
            Console.WriteLine(parsedData);
        }
    }
}