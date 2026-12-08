public class DeiceRepository : IDeviceRepository
{
    public List<Device> GetAll() => _devices;
    private List<Device> _devices => new List<Device>() { new Device("Salon", DeviceType.Light) };
}