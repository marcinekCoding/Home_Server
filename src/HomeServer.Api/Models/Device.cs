namespace HomeServer.Api.Models;

public class Device : IDevice
{
    public static int next_id = 1;
    public string Name { get; set; }
    private int _id;
    public int Id
    {
        get { return _id; }
    }
    public bool isOn { get; set; }
    
    public Device(string name)
    {
        Name = name;
        isOn = false;
        _id = next_id++;
    }
}