using System;
using IndependentWork16.Interfaces;

namespace IndependentWork16.Implementations
{
    public class InMemoryWeatherRepository : IWeatherRepository
    {
        public void Save(string parsedData)
        {
            Console.WriteLine("Data saved to in-memory storage.");
        }
    }
}