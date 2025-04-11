public class Solution
{
    public static List<int> cache = new();

    static Solution()
    {
        for (var i = 1; i < 10; i++)
        {
            cache.Add(i * 11);
        }

        for (var x = 1000; x < 10_000; x++)
        {
            var left = x / 1000 + (x % 1000) / 100;
            var right = (x % 100) / 10 + x % 10;

            if (left == right)
                cache.Add(x);
        }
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