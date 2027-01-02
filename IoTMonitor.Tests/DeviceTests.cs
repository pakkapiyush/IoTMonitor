using IoTMonitor;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IoTMonitor.Tests;

// Unit tests, written as Arrange, Act, Assert
[TestClass]
public class DeviceTests
{
    private string _path = "";
    private DeviceManager _manager = null!;

    // Runs before each test: a fresh manager with its own temporary file
    [TestInitialize]
    public void Setup()
    {
        _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");
        _manager = new DeviceManager(new JsonDeviceRepository(_path));
    }

    // Runs after each test: delete the temporary file
    [TestCleanup]
    public void Cleanup() => File.Delete(_path);

    // Helper to avoid repeating the same code in every test
    private void Add(string id, string name, string ip) =>
        _manager.Add(DeviceFactory.Create("router", id, name, ip));

    [TestMethod]
    public void Add_ValidDevice_IsStored()
    {
        Add("D1", "Office", "192.168.1.1");
        Assert.AreEqual(1, _manager.Devices.Count);
    }

    // "d1" and "D1" count as the same ID
    [TestMethod]
    public void Add_DuplicateId_Throws()
    {
        Add("D1", "Office", "192.168.1.1");
        Assert.ThrowsExactly<InvalidOperationException>(() => Add("d1", "Lab", "192.168.1.2"));
    }

    // "1" is not a complete IP address, so it must be rejected
    [TestMethod]
    public void Create_InvalidIp_Throws()
    {
        Assert.ThrowsExactly<ArgumentException>(() => Add("D1", "Office", "1"));
    }

    [TestMethod]
    public void UpdateStatus_ChangesStatus()
    {
        Add("D1", "Office", "192.168.1.1");
        _manager.UpdateStatus("D1", DeviceStatus.Online);
        Assert.AreEqual(DeviceStatus.Online, _manager.FindById("D1")!.Status);
    }

    // Added out of order to check the binary search sorts first
    [TestMethod]
    public void FindById_And_SearchByName_FindDevice()
    {
        Add("D2", "Lab", "10.0.0.2");
        Add("D1", "Office", "10.0.0.1");
        Assert.AreEqual("Office", _manager.FindById("d1")!.Name);
        Assert.AreEqual("D2", _manager.SearchByName("la")[0].Id);
    }

    [TestMethod]
    public void InsertionSort_SortsByName()
    {
        Add("D1", "Zulu", "10.0.0.1");
        Add("D2", "Alpha", "10.0.0.2");
        var sorted = _manager.Sorted(new InsertionSort(), DeviceManager.CompareByName);
        Assert.AreEqual("Alpha", sorted[0].Name);
    }

    // A second manager reads the file, like restarting the program
    [TestMethod]
    public void SaveThenLoad_KeepsSubclass()
    {
        Add("D1", "Office", "10.0.0.1");
        var reloaded = new DeviceManager(new JsonDeviceRepository(_path));
        Assert.IsInstanceOfType(reloaded.Devices[0], typeof(Router));
    }
}