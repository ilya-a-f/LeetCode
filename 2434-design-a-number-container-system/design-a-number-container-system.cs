public class NumberContainers
{
    Dictionary<int, int> idx2num = new();
    Dictionary<int, SortedSet<int>> num2idx = new();

    public NumberContainers() { }

    public void Change(int index, int number)
    {
        if (idx2num.TryGetValue(index, out var old))
        {
            if (old == number)
                return;

            num2idx[old].Remove(index);
        
            //if (num2idx[old].Count == 0)
             //   num2idx.Remove(old);
        }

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