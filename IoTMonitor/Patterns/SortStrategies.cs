namespace IoTMonitor;

// Strategy pattern: the sorting method can be swapped
public interface ISortStrategy
{
    void Sort(List<Device> devices, Comparison<Device> compare);
}

// Manual algorithm
public class InsertionSort : ISortStrategy
{
    public void Sort(List<Device> devices, Comparison<Device> compare)
    {
        for (int i = 1; i < devices.Count; i++)
        {
            Device current = devices[i];
            int j = i - 1;
            while (j >= 0 && compare(devices[j], current) > 0)
            {
                devices[j + 1] = devices[j];
                j--;
            }
            devices[j + 1] = current;
        }
    }
}

// Built-in sort, for comparison
public class BuiltInSort : ISortStrategy
{
    public void Sort(List<Device> devices, Comparison<Device> compare) => devices.Sort(compare);
}

