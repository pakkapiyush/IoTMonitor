using IoTMonitor;

try
{
    var manager = new DeviceManager(new JsonDeviceRepository("devices.json"));
    new Menu(manager).Run();
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
{
    Console.WriteLine($"Cannot open the data file: {ex.Message}");
}
