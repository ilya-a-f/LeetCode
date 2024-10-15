public class FirstUnique
{
    LinkedList<int> list = new();

    Dictionary<int, LinkedListNode<int>> dict = new();

    public FirstUnique(int[] nums) => Array.ForEach(nums, Add);

    public int ShowFirstUnique() => list.First?.Value ?? -1;

    public void Add(int value)
    {
        if (!dict.TryGetValue(value, out var node))
        {
            dict[value] = list.AddLast(value);
        }
        else if (node is not null)
        {
            dict[value] = null;
            list.Remove(node);
        }
    }
}