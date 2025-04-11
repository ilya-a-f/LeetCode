public class Solution
{
    const int Max = 10_000;
    public static List<int> cache = new();

    static Solution()
    {
        for (var x = 1; x <= Max; x++)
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
        var lower = index < 0 ? ~index : index;
        var upper = Math.Abs(cache.BinarySearch(high) + 1);
        return upper - lower;
    }
}