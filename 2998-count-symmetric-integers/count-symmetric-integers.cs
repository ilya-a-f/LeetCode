public class Solution
{
    public static List<int> cache = new();

    static Solution()
    {
        Span<char> buff = stackalloc char[5];

        for (var x = 1; x <= 10_000; x++)
        {
            x.TryFormat(buff, out var len);

            if (int.IsEvenInteger(len))
            {
                var sum = 0;

                for (var i = 0; i < len; i++)
                    sum += (i < len / 2) ? buff[i] : -buff[i];

                if (sum == 0)
                    cache.Add(x);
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