using HomeServer.Api.Attributes;

namespace HomeServer.Api.Models;

[DeviceInfo("socket")]
public class Socket : Device
{
    public Socket(string name) : base(name) {}
}