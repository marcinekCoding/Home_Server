// See https://aka.ms/new-console-template for more information

using HomeServer.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IDeviceRepository,DeviceRepository>();

var app = builder.Build();
app.MapGet("/devices", (IDeviceRepository repository) =>  repository.GetAll());
app.Run();
