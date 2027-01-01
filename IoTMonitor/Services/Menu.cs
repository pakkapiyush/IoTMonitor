namespace IoTMonitor;

public class Menu
{
    private readonly DeviceManager _manager;
    public Menu(DeviceManager manager) => _manager = manager;

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n1 Add  2 View  3 Update status  4 Find by ID  5 Search name");
            Console.WriteLine("6 Sort by name (insertion)  7 Sort by ID (built-in)  8 Report  0 Exit");
            string choice = Ask("Choice");
            if (choice == "0") return;

            try
            {
                switch (choice)
                {
                    case "1":
                        _manager.Add(DeviceFactory.Create(Ask("Type (router/sensor/camera)"),
                            Ask("ID"), Ask("Name"), Ask("IP address")));
                        Console.WriteLine("Device added.");
                        break;
                    case "2":
                        Show(_manager.Devices);
                        break;
                    case "3":
                        string id = Ask("ID");
                        string input = Ask("Status (1 Online, 2 Offline, 3 Maintenance)");
                        if (!int.TryParse(input, out int number) || number < 1 || number > 3)
                            throw new ArgumentException("Enter 1, 2 or 3.");
                        _manager.UpdateStatus(id, (DeviceStatus)(number - 1));
                        Console.WriteLine("Status updated.");
                        break;
                    case "4":
                        Console.WriteLine(_manager.FindById(Ask("ID"))?.GetDetails() ?? "Not found.");
                        break;
                    case "5":
                        Show(_manager.SearchByName(Ask("Name contains")));
                        break;
                    case "6":
                        Show(_manager.Sorted(new InsertionSort(), DeviceManager.CompareByName));
                        break;
                    case "7":
                        Show(_manager.Sorted(new BuiltInSort(), DeviceManager.CompareById));
                        break;
                    case "8":
                        _manager.ExportReport("report.csv");
                        Console.WriteLine("Saved report.csv");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException
                                       or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Logger.Instance.Log($"Error: {ex.Message}");
            }
        }
    }

    private static string Ask(string prompt)
    {
        Console.Write($"{prompt}: ");
        // null means input has closed, so treat it as Exit
        return Console.ReadLine()?.Trim() ?? "0";
    }

    private static void Show(IReadOnlyList<Device> devices)
    {
        if (devices.Count == 0) Console.WriteLine("No devices.");
        foreach (Device device in devices) Console.WriteLine(device.GetDetails());
    }
}

