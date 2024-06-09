record struct Value(int SnapId, int Val);

public class SnapshotArray
{
    int currentSnapId = 0;

    Dictionary<int, List<Value>> dict = new();

    static IComparer<Value> comparer =
        Comparer<Value>.Create((a, b) => a.SnapId - b.SnapId);

    public SnapshotArray(int length) => dict.EnsureCapacity(length);

    public int Snap() => currentSnapId++;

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

    public int Get(int index, int snapId)
    {
        if (!dict.TryGetValue(index, out var values))
            return 0;

        var target = new Value(snapId, int.MaxValue);
        var i = values.BinarySearch(target, comparer);
        var upperBound = Math.Abs(i + 1);
        return values[upperBound - 1].Val;
    }
}