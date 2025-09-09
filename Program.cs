var counter = new HitCounter();

counter.Record(1);
counter.Record(2);
counter.Record(3);
counter.Record(300);

Console.WriteLine($"Total hits: {counter.Total()}"); // 4
Console.WriteLine($"Hits in range [2, 3]: {counter.Range(2, 3)}"); // 2
Console.WriteLine($"Hits in range [1, 299]: {counter.Range(1, 299)}"); // 3

public class HitCounter
{
    private readonly List<int> _timestamps;

    public HitCounter()
    {
        _timestamps = new List<int>();
    }

    public void Record(int timestamp)
    {
        _timestamps.Add(timestamp); // O(1) amortized, assumes non-decreasing timestamps
    }

    public int Total()
    {
        return _timestamps.Count; // O(1)
    }

    public int Range(int lower, int upper)
    {
        // Use binary search to find the left and right boundaries
        int leftIndex = _timestamps.BinarySearch(lower);
        if (leftIndex < 0) leftIndex = ~leftIndex; // Convert to insertion point

        int rightIndex = _timestamps.BinarySearch(upper);
        if (rightIndex < 0) rightIndex = ~rightIndex - 1; // Convert to last valid index

        // Ensure indices are within bounds
        leftIndex = Math.Max(0, leftIndex);
        rightIndex = Math.Min(_timestamps.Count - 1, Math.Max(leftIndex, rightIndex));

        // Count hits in range [leftIndex, rightIndex]
        return rightIndex - leftIndex + 1;
    }
}