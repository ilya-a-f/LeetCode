public class Solution
{
    public bool CanArrange(int[] arr, int k)
    {
        var dict = new Dictionary<int, int>();

        foreach (var num in arr)
        {
            var a = (num % k + k) % k;
            var b = (k - a) % k;

            switch (dict.TryGetValue(b, out var c))
            {
                case true when c == 1:
                    dict.Remove(b);
                    break;
                
                case true:
                    dict[b] -= 1;
                    break;
                
                case false:
                    dict[a] = dict.GetValueOrDefault(a) + 1;
                    break;
            }                
        }

        return dict.Count == 0;
    }
}