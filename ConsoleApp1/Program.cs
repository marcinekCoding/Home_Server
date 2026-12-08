// See https://aka.ms/new-console-template for more information

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Device lamp1 = new Device("Salon",DeviceType.Light);
List<Device> devices = new List<Device>();
devices.Add(lamp1);

app.MapGet("/devices",() => devices);
app.Run();
