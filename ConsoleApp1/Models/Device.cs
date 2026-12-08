public class Device : IDevice
{
    public string Name { get; set; }
    private int _id;
    public int Id
    {
        get { return _id; }
    }
    public DeviceType DeviceType { get; private set; }
    public bool isOn { get; set; }
    
    public Device(string name,DeviceType? type = null)
    {
        Name = name;
        type = type;
        isOn = false;
    }
}