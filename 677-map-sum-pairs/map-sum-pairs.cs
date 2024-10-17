public class MapSum
{
    Dictionary<string, int> sums = new();
    Dictionary<string, int> vals = new();
    
    public void Insert(string key, int val)
    {
        var prev = vals.GetValueOrDefault(key);
        vals[key] = val;

        for (var i = 0; i <= key.Length; i++)
        {
            var prefix = key[..i];
            sums.TryAdd(prefix, 0);
            sums[prefix] += val - prev;
        }        
    }
    
    public int Sum(string prefix) =>
        sums.GetValueOrDefault(prefix);
}