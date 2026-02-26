using IndependentWork16.Interfaces;

namespace IndependentWork16.Implementations
{
    public class MockWeatherApiClient : IWeatherApiClient
    {
        public string GetRawData()
        {
            return "{ temp:25, city:'Rivne' }";
        }
    }
}