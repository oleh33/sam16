using IndependentWork16.Interfaces;

namespace IndependentWork16.Implementations
{
    public class SimpleWeatherParser : IWeatherParser
    {
        public string Parse(string rawData)
        {
            return "Temperature: 25°C in Rivne";
        }
    }
}