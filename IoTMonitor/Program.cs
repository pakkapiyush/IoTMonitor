using IoTMonitor;

// Program entry point: creates the objects and starts the menu
try
{
    // The repository loads and saves devices in devices.json.
    // It is passed into the manager (dependency injection),
    // so storage can be changed without rewriting the manager.
    var manager = new DeviceManager(new JsonDeviceRepository("devices.json"));

    // The menu handles user input; the manager handles the logic
    new Menu(manager).Run();
}
// Stops the program crashing if the data file is locked or access is denied
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
{
    Console.WriteLine($"Cannot open the data file: {ex.Message}");
}
