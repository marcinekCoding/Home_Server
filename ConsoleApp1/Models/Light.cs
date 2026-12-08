[DeviceInfo("Light")]
public class Light : Device
{
    private int _brightness;
    public int Brightness => _brightness;

    public Light(string name, int brightness = 0) : base(name)
    {
        _brightness = brightness;
    }
}