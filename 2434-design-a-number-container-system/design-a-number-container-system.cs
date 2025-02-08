public class NumberContainers
{
    Dictionary<int, int> idx2num = new();
    Dictionary<int, SortedSet<int>> num2idx = new();

    public void Change(int index, int number)
    {
        var found = idx2num.TryGetValue(index, out var prev);

        if (found && prev == number)
            return;

        if (found && prev != number)
            num2idx[prev].Remove(index);

        if (found && num2idx[prev].Count == 0)
            num2idx.Remove(prev);

        if (!num2idx.TryGetValue(number, out var indices))
            num2idx[number] = indices = new();

        idx2num[index] = number;
        indices.Add(index);
    }

    public int Find(int number)
    {
        num2idx.TryGetValue(number, out var indices);
        return indices?.Count > 0 ? indices.Min : -1;
    }
}