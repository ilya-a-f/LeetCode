public class FirstUnique
{
    LinkedList<int> list = new();
    Dictionary<int, LinkedListNode<int>> dict = new();

    public FirstUnique(int[] nums)
    {
        dict.EnsureCapacity(nums.Length);

        foreach (var num in nums)
            Add(num);
    }

    public void Add(int value)
    {
        if (!dict.TryGetValue(value, out var node))
            dict[value] = list.AddLast(value);
        else if (node != null)
        {
            dict[value] = null;
            list.Remove(node);
        }
    }

    public int ShowFirstUnique() => list.First?.Value ?? -1;
}