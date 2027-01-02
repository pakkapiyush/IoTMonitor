namespace IoTMonitor;

// Factory pattern: one place decides which subclass to create
public static class DeviceFactory
{
    public static Device Create(string type, string id, string name, string ip) =>
        // Ignore spaces and capitals, so " Router " also works
        type.Trim().ToLower() switch
        {
            // New devices start as Offline until the user updates them
            "router" => new Router(id, name, ip, DeviceStatus.Offline, DateTime.Now),
            "sensor" => new Sensor(id, name, ip, DeviceStatus.Offline, DateTime.Now),
            "camera" => new Camera(id, name, ip, DeviceStatus.Offline, DateTime.Now),

            // Any other type is rejected; the menu shows this message
            _ => throw new ArgumentException("Type must be router, sensor or camera.")
        };
}s

