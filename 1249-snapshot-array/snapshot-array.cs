public class SnapshotArray
{
    int currentSnapId = 0;

    Dictionary<int, List<Value>> dict = new();

    public SnapshotArray(int length) => dict.EnsureCapacity(length);

    public void Set(int index, int val)
    {
        if (!dict.TryGetValue(index, out var values))
        {
            values = dict[index] = new();
            values.Add(new Value(0, 0));
        }

        if (values.Any() && values[^1].SnapId == currentSnapId)
            values[^1] = values[^1] with { Val = val };
        else
            values.Add(new Value(currentSnapId, val));
    }

    public int Snap() => currentSnapId++;

    public int Get(int index, int snapId)
    {
        if (!dict.TryGetValue(index, out var values))
            return 0;

        var i = BinarySearch(values, snapId);            
        return values[i].Val;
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

record struct Value(int SnapId, int Val);