public class Solution
{
    public static List<int> cache = new();

    static Solution()
    {
        for (var i = 1; i <= 10_000; i++)
            if (IsSymmetric(i))
                cache.Add(i);
    }

    public int CountSymmetricIntegers(int low, int high)
    {
        var lowerBound = cache.BinarySearch(low);
        lowerBound = lowerBound < 0 ? ~lowerBound : lowerBound;
        var upperBound = Math.Abs(cache.BinarySearch(high) + 1);
        return upperBound - lowerBound;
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