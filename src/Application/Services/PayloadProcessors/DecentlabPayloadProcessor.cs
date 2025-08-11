using System.Text.Json;
using Application.DataTransferObjects;
using Application.Interfaces;

namespace Application.Services.PayloadProcessors;

public class DecentlabPayloadProcessor : IPayloadProcessor
{
    public bool CanProcess(string? deviceId)
    {
        return deviceId?.Contains("decentlab") ?? false;
    }

    public void ProcessPayload(JsonElement payload, WeatherDataPoint weatherDataPoint)
    {
        var decentlabPayload = payload.Deserialize<DecodedPayloadDecentlab>();
        if (decentlabPayload != null)
        {
            weatherDataPoint.Temperature = Math.Round(decentlabPayload.Temperature!.Value, 2);
            weatherDataPoint.Battery = Math.Round(decentlabPayload.BatteryVoltage.Value, 2);
        }
    }
}