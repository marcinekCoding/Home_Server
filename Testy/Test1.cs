namespace Testy;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void GetAll_contains_Salon()
    {
        var rpeository = new DeviceRepository();
        var devices = rpeository.GetAll();
        
        Assert.IsTrue(devices.Any(p=>p.Name == "Salon"));

    }
}
