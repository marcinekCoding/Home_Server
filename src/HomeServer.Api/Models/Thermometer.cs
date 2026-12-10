using HomeServer.Api.Attributes;

namespace HomeServer.Api.Models;

[DeviceInfo("Thermometer")]
public class Thermometer : Device
{
    private float _temperature;
    public float Temperature => _temperature;

    public Thermometer(string name, float temperature) : base(name)
    {
        _temperature = temperature;
    }
}