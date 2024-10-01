using System.Runtime.InteropServices;

public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var dict = new Dictionary<int, int>();

        foreach (var num in arr)
        {
            var a = (num % k + k) % k;
            var b = (k - a) % k;

            if (dict.TryGetValue(b, out var c))
            {
                if (--dict[b] == 0)
                    dict.Remove(b);
            }
            else
                dict[a] = dict.GetValueOrDefault(a) + 1;
        }

        return !dict.Any();
    }
}