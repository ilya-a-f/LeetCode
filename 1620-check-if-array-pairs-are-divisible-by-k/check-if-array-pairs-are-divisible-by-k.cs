public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var dict = new Dictionary<int, int>();

        foreach (var num in arr)
        {
            var a = (num % k + k) % k;
            var b = (k - a) % k;

            if (dict.GetValueOrDefault(b) > 0)
                dict[b] -= 1;
            else
                dict[a] = dict.GetValueOrDefault(a) + 1;
        }
        var items = dict.Select(kv => $"[{kv.Key}, {kv.Value}]");
        var str = string.Join(", ", items);
        Console.WriteLine(str);

        return dict.All(kv => kv.Value == 0);
    }
}