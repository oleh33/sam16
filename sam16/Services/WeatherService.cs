using IndependentWork16.Interfaces;

namespace IndependentWork16.Services
{
    public class WeatherService
    {
        private readonly IWeatherApiClient _apiClient;
        private readonly IWeatherParser _parser;
        private readonly IWeatherRepository _repository;
        private readonly IWeatherDisplay _display;

        public WeatherService(
            IWeatherApiClient apiClient,
            IWeatherParser parser,
            IWeatherRepository repository,
            IWeatherDisplay display)
        {
            _apiClient = apiClient;
            _parser = parser;
            _repository = repository;
            _display = display;
        }

        public void ProcessWeather()
        {
            var raw = _apiClient.GetRawData();
            var parsed = _parser.Parse(raw);
            _repository.Save(parsed);
            _display.Show(parsed);
        }
    }
}