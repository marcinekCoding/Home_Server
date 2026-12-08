public class Device : IDevice
{
    public static int next_id = 1;
    public string Name { get; set; }
    private int _id;
    public int Id
    {
        get { return _id; }
    }
    public DeviceType DeviceType { get; private set; }
    public bool isOn { get; set; }
    
    public Device(string name,DeviceType type = DeviceType.Device)
    {
        Name = name;
        DeviceType = type;
        isOn = false;
        _id = next_id++;
    }
}