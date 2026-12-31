namespace IoTMonitor;

// Factory pattern: one place decides which subclass to create
public static class DeviceFactory
{
    public static Device Create(string type, string id, string name, string ip) =>
        type.Trim().ToLower() switch
        {
            "router" => new Router(id, name, ip, DeviceStatus.Offline, DateTime.Now),
            "sensor" => new Sensor(id, name, ip, DeviceStatus.Offline, DateTime.Now),
            "camera" => new Camera(id, name, ip, DeviceStatus.Offline, DateTime.Now),
            _ => throw new ArgumentException("Type must be router, sensor or camera.")
        };
}

