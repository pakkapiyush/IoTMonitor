using System.Text.Json.Serialization;

namespace IoTMonitor;

// The only states a device can be in
public enum DeviceStatus { Online, Offline, Maintenance }

// Base class. The attributes let JSON reload the correct subclass.
[JsonDerivedType(typeof(Router), "router")]
[JsonDerivedType(typeof(Sensor), "sensor")]
[JsonDerivedType(typeof(Camera), "camera")]
public abstract class Device
{
    // Encapsulation: values can't be changed freely from outside
    public string Id { get; }
    public string Name { get; }
    public string IpAddress { get; }
    public DeviceStatus Status { get; private set; }
    public DateTime LastUpdated { get; private set; }

    protected Device(string id, string name, string ipAddress, DeviceStatus status, DateTime lastUpdated)
    {
        // Validation: an invalid device can never be created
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

    // A valid IP has four numbers from 0 to 255, separated by dots
    public static bool IsValidIp(string? ip)
    {
        string[] parts = (ip ?? "").Split('.');
        return parts.Length == 4 &&
               parts.All(p => p.All(char.IsAsciiDigit) && byte.TryParse(p, out _));
    }

    // The only way to change status, so the time is always recorded
    public void UpdateStatus(DeviceStatus status)
    {
        Status = status;
        LastUpdated = DateTime.Now;
    }

    // Each subclass overrides this (polymorphism)
    public abstract string GetDetails();

    // Shared text, so subclasses don't repeat it
    protected string CommonDetails() => $"{Id} | {Name} | {IpAddress} | {Status}";
}

// Inheritance: each device type reuses everything in Device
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