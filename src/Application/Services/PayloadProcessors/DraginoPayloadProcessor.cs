using System.Text.Json;
using Application.DataTransferObjects;
using Application.Interfaces;

namespace Application.Services.PayloadProcessors;

public class DraginoPayloadProcessor : IPayloadProcessor
{
    public bool CanProcess(string? deviceId)
    {
        return deviceId?.Contains("dragino") ?? false;
    }

    public void ProcessPayload(JsonElement payload, WeatherDataPoint weatherDataPoint)
    {
        var draginoPayload = payload.Deserialize<DecodedPayloadDragino>();
        if (draginoPayload != null)
        {
            weatherDataPoint.Temperature = Math.Round(draginoPayload.Temperatur, 2);
            weatherDataPoint.Battery = Math.Round(draginoPayload.Battery, 2);
        }
    }
}