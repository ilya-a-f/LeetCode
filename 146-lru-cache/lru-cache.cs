public class LRUCache
{
    record struct Entry(int Key, int Value);

    int capacity = 0;
    LinkedList<Entry> list = new();
    Dictionary<int, LinkedListNode<Entry>> dict = new();

    public LRUCache(int capacity)
    {
        this.capacity = capacity;
    }

    public int Get(int key)
    {
        if (!dict.TryGetValue(key, out var node))
            return -1;

        list.Remove(node);
        list.AddFirst(node);
        return node.Value.Value;
    }

    public void Put(int key, int value)
    {
        if (dict.TryGetValue(key, out var node))
        {
            list.Remove(node);
            list.AddFirst(node);
            node.ValueRef.Value = value;
            return;
        }

        if (dict.Count == capacity)
        {
            var last = list.Last;
            list.Remove(last);
            dict.Remove(last.Value.Key);
        }

        var entry = new Entry(key, value);
        var first = list.AddFirst(entry);
        dict[key] = first;
    }
}