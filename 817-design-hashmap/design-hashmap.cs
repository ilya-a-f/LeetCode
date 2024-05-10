public class MyHashMap
{
    List<int> keys = new();
    List<int> values = new();

    public MyHashMap() { }
    
    public void Put(int key, int value)
    {
        var index = keys.BinarySearch(key);
        if (index >= 0)
        {
            values[index] = value;
        }
        else
        {
            keys.Insert(~index, key);
            values.Insert(~index, value);
        }
    }
    
    public int Get(int key)
    {
        var index = keys.BinarySearch(key);
        if (index >= 0)
            return values[index];
        else
            return -1;
    }
    
    public void Remove(int key)
    {
        var index = keys.BinarySearch(key);
        if (index >= 0)
        {
            keys.RemoveAt(index);
            values.RemoveAt(index);
        }        
    }
}