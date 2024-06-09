public class SnapshotArray
{
    int SnapId = 0;

    record struct Value(int SnapId, int Val);

    Dictionary<int, List<Value>> dict = new();

    public SnapshotArray(int length)
    {
        dict.EnsureCapacity(length);
    }

    public void Set(int index, int val)
    {
        if (!dict.TryGetValue(index, out var values))
            values = dict[index] = new();

        if (values.Any() && values[^1].SnapId == SnapId)
            values[^1] = values[^1] with { Val = val };
        else
            values.Add(new Value(SnapId, val));
    }

    public int Snap()
    {
        return SnapId++;
    }

    public int Get(int index, int snapId)
    {
        if (!dict.TryGetValue(index, out var values))
            return 0;

        var i = BinarySearch(values, snapId);
        /*
        Console.WriteLine("[" + string.Join(", ", values) + "]");
        Console.WriteLine($"index={index} snapId={snapId} i={i}");
        if (i < 0 || i >= values.Count)
        {
            Console.WriteLine("Error!! " + i);
            return 0;
        }
        */
            
        return i == -1 ? 0 : values[i].Val;
    }

    private int BinarySearch(IList<Value> list, int snapId)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid].SnapId > snapId)
                right = mid;
            else
                left = mid + 1;
        }

        return left - 1;
    }
}
