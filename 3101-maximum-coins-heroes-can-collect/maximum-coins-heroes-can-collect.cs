public class Solution
{
    public long[] MaximumCoins(int[] heroes, int[] monsters, int[] coins)
    {
        var sum = 0L;
        Array.Sort(monsters, coins);
        var prefix = Array.ConvertAll(coins, c => sum += c);
        return Array.ConvertAll(heroes, h =>
        {
            var i = monsters.BinarySearch(m => m > h);
            return prefix.ElementAtOrDefault(i - 1);
        });
    }
}

public static class Extensions
{
    public static int BinarySearch(this IList<int> list, Predicate<int> predicate)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (predicate(list[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}