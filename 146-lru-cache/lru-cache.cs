public class LRUCache
{
    int capacity;
    LinkedList<Entry> list;
    Dictionary<int, LinkedListNode<Entry>> dict;

    record struct Entry(int Key, int Value);

    public LRUCache(int capacity)
    {
        this.list = new();
        this.dict = new(capacity);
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

        var entry = new Entry(key, value);
        dict[key] = list.AddFirst(entry);

        if (list.Count > capacity)
        {
            dict.Remove(list.Last.Value.Key);
            list.Remove(list.Last);
        }
    }
}