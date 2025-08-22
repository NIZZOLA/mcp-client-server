using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace McpWeatherServer;

[McpServerToolType]
public class WeatherTools
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public WeatherTools(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OpenWeatherMap:ApiKey"];
        if (_apiKey == null)
        {
            throw new ArgumentNullException("OpenWeather key not rovided in configuration.");
        }
    }

    [McpServerTool, Description ("Obtém a temperatura atual de uma cidade")]
    public async Task<string> GetTemperatureAsync(string city)
    {
        try
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var weatherData = JsonSerializer.Deserialize<WeatherResponse>(content);

            return JsonSerializer.Serialize(new
            {
                City = weatherData.name,
                Temperature = weatherData.main.temp,
                Description = weatherData.weather[0].description,
                Timestamp = System.DateTime.UtcNow
            });
        }
        catch (HttpRequestException ex)
        {
            return $"Erro ao consultar a temperatura: {ex.Message}";
        }
    }
}

// Classes para deserialização do JSON da OpenWeatherMap
public class WeatherResponse
{
    public MainData main { get; set; }
    public WeatherData[] weather { get; set; }
    public string name { get; set; }
}

public class MainData
{
    public float temp { get; set; }
}

public class WeatherData
{
    public string description { get; set; }
}