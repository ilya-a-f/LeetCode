public class NumberContainers
{
    Dictionary<int, int> index2number = new();
    Dictionary<int, SortedSet<int>> number2indices = new();

    public NumberContainers() { }
    
    public void Change(int index, int number)
    {
        if (index2number.TryGetValue(index, out var old))
            number2indices[old].Remove(index);

        if (!number2indices.TryGetValue(number, out var indices))
            number2indices[number] = indices = new();

        number2indices[number].Add(index);
        index2number[index] = number;
    }
    
    public int Find(int number)
    {
        number2indices.TryGetValue(number, out var indices);

        if (indices != null && indices.Count != 0)
            return indices.Min;
        else
            return -1;
    }
}