public class Solution
{
    public static List<int> cache = new();

    static Solution()
    {
        Span<char> buf = stackalloc char[5];

        for (var x = 1; x <= 10_000; x++)
        {
            x.TryFormat(buf, out var len);

            if (int.IsEvenInteger(len))
            {
                var sum = 0;

                for (var i = 0; i < len; i++)
                    sum += (i < len / 2) ? buf[i] : -buf[i];

                if (sum == 0)
                    cache.Add(x);
            }
        }
    }

    public int CountSymmetricIntegers(int low, int high)
    {
        var index = cache.BinarySearch(low);
        var lower = index < 0 ? ~index : index;
        var upper = Math.Abs(cache.BinarySearch(high) + 1);
        return upper - lower;
    }
}