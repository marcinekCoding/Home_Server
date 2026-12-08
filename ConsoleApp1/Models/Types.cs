public enum DeviceType
{
    Light,
    Socket,
    Rgb_light,
    Termometr,
    Device,
};

public static class DeviceTypeExtensions
{
    public static string ToDisplayName(this DeviceType deviceType) => deviceType switch
    {
        DeviceType.Light => "Lampka",
        DeviceType.Termometr => "Czujnik temperatury",
        _ => deviceType.ToString()
    };
}