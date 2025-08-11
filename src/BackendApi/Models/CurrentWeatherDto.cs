namespace BackendApi.Models;

public class CurrentWeatherDto
{
    public string City { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public int Humidity { get; set; }
    public int Pressure { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public double WindSpeed { get; set; }
    public int WindDegree { get; set; }
    public DateTime DateTime { get; set; }
}