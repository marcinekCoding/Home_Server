using HomeServer.Api.Repositories;

namespace Testy.DeviceRepositoryTests;

[TestClass]
public sealed class DeviceRepositoryTests
{
    [TestMethod]
    public void GetAll_contains_Salon()
    {
        var rpeository = new DeviceRepository();
        var devices = rpeository.GetAll();
        
        Assert.IsTrue(devices.Any(p=>p.Name == "Salon"));

    }
}
