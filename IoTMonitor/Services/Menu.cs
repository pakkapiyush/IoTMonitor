namespace IoTMonitor;

// User interface: reads input and shows output; the logic is in DeviceManager
public class Menu
{
    private readonly DeviceManager _manager;
    public Menu(DeviceManager manager) => _manager = manager;

    public void Run()
    {
        // Keep showing the menu until the user chooses 0
        while (true)
        {
            Console.WriteLine("\nIoT Monitor Menu:");
            Console.WriteLine("\n 1. Add\n 2. View\n 3. Update status\n 4. Find by ID\n 5. Search name\n 6. Sort by name (insertion)\n 7. Sort by ID (built-in)\n 8. Report\n 0. Exit");
            string choice = Ask("Choice");
            if (choice == "0") return;

            try
            {
                switch (choice)
                {
                    case "1":
                        // The factory creates the device, the manager stores it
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
                        // Accept only 1 to 3; the enum starts at 0, so subtract 1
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
                        // Strategy pattern: pass in the sort method to use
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
            // Show and log expected errors, then return to the menu
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException
                                       or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Logger.Instance.Log($"Error: {ex.Message}");
            }
        }
    }

    // Shows a prompt and returns the trimmed input
    private static string Ask(string prompt)
    {
        Console.Write($"{prompt}: ");
        // null means input has closed, so treat it as Exit
        return Console.ReadLine()?.Trim() ?? "0";
    }

    // Each device prints its own details (polymorphism)
    private static void Show(IReadOnlyList<Device> devices)
    {
        if (devices.Count == 0) Console.WriteLine("No devices.");
        foreach (Device device in devices) Console.WriteLine(device.GetDetails());
    }
}