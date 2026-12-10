namespace HomeServer.Api.Attributes;

public class DeviceInfoAttribute : Attribute
{
    private string name;
    private string description;
    public DeviceInfoAttribute(string name,string description = "")
    {
        this.name = name;
        this.description = description;
    }
}