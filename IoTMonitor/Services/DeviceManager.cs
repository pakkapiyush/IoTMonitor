using System.Text;

namespace IoTMonitor;

// Holds the program logic: add, update, search, sort and report
public class DeviceManager
{
    private readonly IDeviceRepository _repository;
    private readonly List<Device> _devices;

    // Read-only view, so other classes can't add or remove directly
    public IReadOnlyList<Device> Devices => _devices;

    public DeviceManager(IDeviceRepository repository)
    {
        _repository = repository;
        try
        {
            _devices = repository.Load();
        }
        // Damaged file: warn, log it and start with an empty list
        catch (InvalidDataException ex)
        {
            Console.WriteLine(ex.Message);
            Logger.Instance.Log(ex.Message);
            _devices = new List<Device>();
        }
    }

    public void Add(Device device)
    {
        // Reject duplicate IDs and IP addresses
        if (FindById(device.Id) != null)
            throw new InvalidOperationException("That ID already exists.");
        if (_devices.Any(d => d.IpAddress == device.IpAddress))
            throw new InvalidOperationException("That IP address already exists.");

        _devices.Add(device);
        // If saving fails, undo the add so memory matches the file
        try { _repository.Save(_devices); }
        catch { _devices.Remove(device); throw; }
        Logger.Instance.Log($"Added device {device.Id}");
    }

    public void UpdateStatus(string id, DeviceStatus status)
    {
        Device device = FindById(id) ?? throw new InvalidOperationException("Device not found.");
        DeviceStatus old = device.Status;

        device.UpdateStatus(status);
        // If saving fails, restore the old status
        try { _repository.Save(_devices); }
        catch { device.UpdateStatus(old); throw; }
        Logger.Instance.Log($"Device {device.Id}: {old} -> {status}");
    }

    // Binary search (needs a list sorted by ID)
    public Device? FindById(string id)
    {
        List<Device> sorted = Sorted(new BuiltInSort(), CompareById);
        int low = 0, high = sorted.Count - 1;
        while (low <= high)
        {
            // Check the middle, then discard the half that can't match
            int mid = low + (high - low) / 2;
            int result = string.Compare(sorted[mid].Id, id.Trim(), StringComparison.OrdinalIgnoreCase);
            if (result == 0) return sorted[mid];
            if (result < 0) low = mid + 1;
            else high = mid - 1;
        }
        return null;
    }

    // Linear search (partial name match)
    public List<Device> SearchByName(string text)
    {
        var matches = new List<Device>();
        foreach (Device device in _devices)
            if (device.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))
                matches.Add(device);
        return matches;
    }

    // Sorts a copy, so the original order is not changed
    public List<Device> Sorted(ISortStrategy strategy, Comparison<Device> compare)
    {
        var copy = new List<Device>(_devices);
        strategy.Sort(copy, compare);
        return copy;
    }

    // Comparison rules passed into the sort methods (ignore capitals)
    public static int CompareById(Device a, Device b) =>
        string.Compare(a.Id, b.Id, StringComparison.OrdinalIgnoreCase);

    public static int CompareByName(Device a, Device b) =>
        string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);

    // CSV health report: status totals, then every device
    public void ExportReport(string path)
    {
        var csv = new StringBuilder("Status,Count\n");
        foreach (DeviceStatus status in Enum.GetValues<DeviceStatus>())
            csv.AppendLine($"{status},{_devices.Count(d => d.Status == status)}");

        csv.AppendLine().AppendLine("ID,Name,IP,Status,LastUpdated");
        foreach (Device d in _devices)
            csv.AppendLine($"{Quote(d.Id)},{Quote(d.Name)},{d.IpAddress},{d.Status},{d.LastUpdated:yyyy-MM-dd HH:mm}");

        File.WriteAllText(path, csv.ToString());
        Logger.Instance.Log($"Report exported to {path}");
    }

    // Quotes keep commas in a name from splitting the CSV column
    private static string Quote(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}