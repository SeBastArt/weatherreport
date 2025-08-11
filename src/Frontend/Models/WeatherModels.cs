namespace Frontend.Models;

public class CurrentWeatherDto
{
    public string City { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public int Humidity { get; set; }
    public double Pressure { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public double WindSpeed { get; set; }
    public int WindDegree { get; set; }
    public DateTime DateTime { get; set; }
}

public class WeatherForecastEntryDto
{
    public DateTime DateTime { get; set; }
    public double Temperature { get; set; }
    public int Humidity { get; set; }
    public double Pressure { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public double WindSpeed { get; set; }
    public int WindDegree { get; set; }
}

public class WeatherForecastDto
{
    public string City { get; set; } = string.Empty;
    public List<WeatherForecastEntryDto> Forecast { get; set; } = new();
}

public class RoomDataPoint
{
    public int Hour { get; set; }
    public double Temperature { get; set; }
}

public class RoomInfo
{
    public string Name { get; set; } = string.Empty;
    public string Eui { get; set; } = string.Empty;
    public double CurrentTemperature { get; set; }
    public List<RoomDataPoint> Data { get; set; } = new();
    public double MinTemperature { get; set; }
    public double MaxTemperature { get; set; }
    public double AverageTemperature { get; set; }
    public string Color { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}