public class NumberContainers
{
    Dictionary<int, int> idx2num = new();
    Dictionary<int, SortedSet<int>> num2idx = new();

    public void Change(int index, int number)
    {
        if (idx2num.TryGetValue(index, out var prev))
        {
            if (prev == number)
                return;

            if (prev != number)
            {
                num2idx[prev].Remove(index);

                if (num2idx[prev].Count == 0)
                    num2idx.Remove(prev);
            }
        }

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