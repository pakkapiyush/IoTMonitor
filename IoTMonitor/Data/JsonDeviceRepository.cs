using System.Text.Json;

namespace IoTMonitor;

// Repository pattern: the rest of the program does not care how data is stored
public interface IDeviceRepository
{
    List<Device> Load();
    void Save(List<Device> devices);
}

public class JsonDeviceRepository : IDeviceRepository
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonDeviceRepository(string path) => _path = path;

    public List<Device> Load()
    {
        // First run: no file yet, so start with an empty list
        if (!File.Exists(_path)) return new List<Device>();

        try
        {
            // Turn the JSON text back into Router, Sensor and Camera objects
            var devices = JsonSerializer.Deserialize<List<Device>>(File.ReadAllText(_path), Options);
            if (devices == null || devices.Any(d => d == null))
                throw new JsonException("The file has no valid device list.");
            return devices;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {
            // Keep a copy so bad data is never lost
            string backup = $"{_path}.{DateTime.Now:yyyyMMddHHmmssfff}.bak";
            File.Copy(_path, backup);
            throw new InvalidDataException($"Data file is damaged. Copy saved as {backup}.", ex);
        }
    }

    // Overwrite the file with the current device list
    public void Save(List<Device> devices) =>
        File.WriteAllText(_path, JsonSerializer.Serialize(devices, Options));
}