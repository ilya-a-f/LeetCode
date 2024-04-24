public class Solution
{
    public static Dictionary<int, bool> cache = new();

    public int CountSymmetricIntegers(int low, int high)
    {
        var result = 0;

        for (var x = low; x <= high; x++)
        {
            if (!cache.TryGetValue(x, out var isSymmetric))
                cache[x] = isSymmetric = IsSymmetric(x);

            result += isSymmetric ? 1 : 0;
        }

        return result;
    }

    public static bool IsSymmetric(int x)
    {
        var s = x.ToString();

        if (int.IsOddInteger(s.Length))
            return false;

        var sum = 0;

        for (var i = 0; i < s.Length; i++)
            sum += (i < s.Length / 2) ? s[i] : -s[i];

        return sum == 0;
    }
}