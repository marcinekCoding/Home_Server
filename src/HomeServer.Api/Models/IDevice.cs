namespace HomeServer.Api.Models;

public interface IDevice
{
    string Name { get; }
    int Id { get; }
    bool isOn { get; set; }
}