public class Solution
{
    public static List<int> cache = new();

    static Solution()
    {
        for (var x = 1; x <= 10_000; x++)
        {
            var s = x.ToString();

            if (int.IsEvenInteger(s.Length))
            {
                var sum = 0;

                for (var i = 0; i < s.Length; i++)
                    sum += (i < s.Length / 2) ? s[i] : -s[i];

                if (sum == 0)
                    cache.Add(x);
            }
        }
    }

    public int CountSymmetricIntegers(int low, int high)
    {
        var index = cache.BinarySearch(low);
        var lowerBound = index < 0 ? ~index : index;
        var upperBound = Math.Abs(cache.BinarySearch(high) + 1);
        return upperBound - lowerBound;
    }
}