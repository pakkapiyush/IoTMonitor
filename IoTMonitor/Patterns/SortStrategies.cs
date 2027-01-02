namespace IoTMonitor;

// Strategy pattern: the sorting method can be swapped
public interface ISortStrategy
{
    // "compare" decides the order, e.g. by name or by ID
    void Sort(List<Device> devices, Comparison<Device> compare);
}

// Manual algorithm: insertion sort, O(n²) in the worst case
public class InsertionSort : ISortStrategy
{
    public void Sort(List<Device> devices, Comparison<Device> compare)
    {
        // The first item counts as sorted, so start from the second
        for (int i = 1; i < devices.Count; i++)
        {
            Device current = devices[i];
            int j = i - 1;

            // Shift bigger items one place right to make a gap
            while (j >= 0 && compare(devices[j], current) > 0)
            {
                devices[j + 1] = devices[j];
                j--;
            }

            // Put the current item into the gap
            devices[j + 1] = current;
        }
    }
}

// Built-in sort, for comparison: O(n log n) on average
public class BuiltInSort : ISortStrategy
{
    public void Sort(List<Device> devices, Comparison<Device> compare) => devices.Sort(compare);
}