public class Solution
{
    public static List<int> cache = new();

    static Solution()
    {
        Span<char> buff = stackalloc char[5];

        for (var x = 1; x <= 10_000; x++)
        {
            if (x < 100 && x % 11 == 0) {
                cache.Add(x);
            } else if (1000 <= x && x < 10000) {
                int left = x / 1000 + (x % 1000) / 100;
                int right = (x % 100) / 10 + x % 10;
                if (left == right) {
                    cache.Add(x);
                }
            }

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