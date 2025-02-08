public class NumberContainers
{
    Dictionary<int, int> idx2num = new();
    Dictionary<int, SortedSet<int>> num2idx = new();

    public NumberContainers() { }

    public void Change(int index, int number)
    {
        var found = idx2num.TryGetValue(index, out var old);

        if (found && old == number)
            return;
                
        if (found && old != number)
            num2idx[old].Remove(index);

        if (!num2idx.TryGetValue(number, out var indices))
            num2idx[number] = indices = new();
    
        num2idx[number].Add(index);
        idx2num[index] = number;
    }

    public int Find(int number)
    {
        var indices = num2idx.GetValueOrDefault(number);
        return indices?.Count > 0 ? indices.Min : -1;
    }
}