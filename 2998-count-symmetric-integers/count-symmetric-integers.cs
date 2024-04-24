public class Solution
{
    public static SortedSet<int> cache =
        new(Enumerable.Range(1, 10_000).Where(IsSymmetric));

    public int CountSymmetricIntegers(int low, int high) =>
        cache.GetViewBetween(low, high).Count;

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