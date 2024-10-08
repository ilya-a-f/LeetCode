public class Solution
{
    public long[] MaximumCoins(int[] heroes, int[] monsters, int[] coins)
    {
        Array.Sort(monsters, coins);

        var sum = 0L;
        var sums = Array.ConvertAll(coins, c => sum += c);

        return Array.ConvertAll(heroes, h =>
        {
            var index = monsters.BinarySearch(h + 1);
            return sums.ElementAtOrDefault(index - 1);
        });
    }
}

public static class Extensions
{
    public static int BinarySearch(this IList<int> list, int target)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid] < target)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}