public interface IDevice
{
    string Name { get; }
    int Id { get; }
    bool isOn { get; set; }
}