public class NumberContainers
{
    Dictionary<int, int> idx2num = new();
    Dictionary<int, SortedSet<int>> num2idx = new();

    public void Change(int index, int number)
    {
        // remove old number
        if (idx2num.TryGetValue(index, out var oldNum))
        {
            if (oldNum == number)
                return;

            var oldIdx = num2idx[oldNum];
            if (oldIdx.Remove(index) && oldIdx.Count == 0)
                num2idx.Remove(oldNum);
        }

        // put new number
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