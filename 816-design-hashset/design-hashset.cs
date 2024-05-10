public class MyHashSet
{
    List<int> keys = new();

    public MyHashSet() { }

    public void Add(int key)
    {
        var index = ~keys.BinarySearch(key);
        if (index >= 0)
            keys.Insert(index, key);
    }

    public void Remove(int key)
    {
        var index = keys.BinarySearch(key);
        if (index >= 0)
            keys.RemoveAt(index);
    }

    public bool Contains(int key)
    {
        return keys.BinarySearch(key) >= 0;
    }
}