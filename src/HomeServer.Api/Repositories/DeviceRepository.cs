using HomeServer.Api.Models;

namespace HomeServer.Api.Repositories;

public class DeviceRepository : IDeviceRepository
{
    public List<Device> GetAll() => _devices;
    private List<Device> _devices = new List<Device>() { new Device("Salon")};
}