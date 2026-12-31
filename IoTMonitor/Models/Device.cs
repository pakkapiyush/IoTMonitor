using System.Text.Json.Serialization;

namespace IoTMonitor;

public enum DeviceStatus { Online, Offline, Maintenance }

// Base class. The attributes let JSON reload the correct subclass.
[JsonDerivedType(typeof(Router), "router")]
[JsonDerivedType(typeof(Sensor), "sensor")]
[JsonDerivedType(typeof(Camera), "camera")]
public abstract class Device
{
    public string Id { get; }
    public string Name { get; }
    public string IpAddress { get; }
    public DeviceStatus Status { get; private set; }
    public DateTime LastUpdated { get; private set; }

    protected Device(string id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("ID is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
        if (!IsValidIp(ipAddress)) throw new ArgumentException("IP must look like 192.168.1.10.");
        if (!Enum.IsDefined(status)) throw new ArgumentException("Unknown status.");

        Id = id.Trim();
        Name = name.Trim();
        IpAddress = ipAddress;
        Status = status;
        LastUpdated = lastUpdated;
    }

    public static bool IsValidIp(string? ip)
    {
        string[] parts = (ip ?? "").Split('.');
        return parts.Length == 4 &&
               parts.All(p => p.All(char.IsAsciiDigit) && byte.TryParse(p, out _));
    }

    public void UpdateStatus(DeviceStatus status)
    {
        Status = status;
        LastUpdated = DateTime.Now;
    }

    // Each subclass overrides this (polymorphism)
    public abstract string GetDetails();

    protected string CommonDetails() => $"{Id} | {Name} | {IpAddress} | {Status}";
}

public class Router : Device
{
    public Router(string id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated)
        : base(id, name, ipAddress, status, lastUpdated) { }

    public override string GetDetails() => $"[Router] {CommonDetails()}";
}

public class Sensor : Device
{
    public Sensor(string id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated)
        : base(id, name, ipAddress, status, lastUpdated) { }

    public override string GetDetails() => $"[Sensor] {CommonDetails()}";
}

public class Camera : Device
{
    public Camera(string id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated)
        : base(id, name, ipAddress, status, lastUpdated) { }

    public override string GetDetails() => $"[Camera] {CommonDetails()}";
}