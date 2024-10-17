public class MapSum
{
    private Dictionary<string, int> dict = new();

    public void Insert(string key, int val) => dict[key] = val;

    public int Sum(string prefix) => dict
        .Where(kv => kv.Key.StartsWith(prefix))
        .Sum(kv => kv.Value);
}