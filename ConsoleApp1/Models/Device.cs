public class Device : IDevice
{
    public string Name { get; set; }
    private int _id;
    public int Id
    {
        get { return _id; }
    }
    public Type type { get; private set; }
    public bool isOn { get; set; }
    
    public Device(string name,Type? type = null)
    {
        Name = name;
        type = type;
        isOn = false;
    }
}