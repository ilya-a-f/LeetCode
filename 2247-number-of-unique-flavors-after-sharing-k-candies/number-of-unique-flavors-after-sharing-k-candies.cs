public class Solution
{
    public int ShareCandies(int[] candies, int k)
    {
        var flavors = candies.GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        var count = flavors.Count;
        var result = int.MinValue;

        for (var i = 0; i < candies.Length; i++)
        {
            if (--flavors[candies[i]] == 0)
                count -= 1;

            if (i - k >= 0 && flavors[candies[i - k]]++ == 0)
                count += 1;

            if (i + 1 >= k && result < count)
                result = count;
        }

        return result;
    }
}