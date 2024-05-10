public class MyHashSet
{
    private List<int> keys;

    public MyHashSet()
    {
        keys = new();
    }

    public void Add(int key)
    {
        if (!keys.Contains(key))
            keys.Add(key);
    }

    public void Remove(int key)
    {
        keys.Remove(key);
    }

    public bool Contains(int key)
    {
        return keys.Contains(key);
    }
}