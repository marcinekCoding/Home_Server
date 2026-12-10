using HomeServer.Api.Models;

namespace HomeServer.Api.Repositories;

public interface IDeviceRepository
{
    List<Device> GetAll();
}