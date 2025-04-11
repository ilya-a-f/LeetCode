public class Solution
{
    public static List<int> cache = new();

    static Solution()
    {
        for (var x = 10; x < 100; x++)
            if (x / 10 == x % 10)
                cache.Add(x);

        for (var x = 1000; x < 10_000; x++)
            if (x / 1000 + x / 100 % 10 == x / 10 % 10 + x % 10)
                cache.Add(x);
    }

    public int CountSymmetricIntegers(int low, int high)
    {
        var i = cache.BinarySearch(low);
        var j = cache.BinarySearch(high);
        var lowerBound = i < 0 ? ~i : i;
        var upperBound = Math.Abs(j + 1);
        return upperBound - lowerBound;
    }
}