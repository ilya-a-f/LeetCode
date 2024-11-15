public class Solution
{
    public int ShareCandies(int[] candies, int k)
    {
        var flavors = candies.GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        var result = int.MinValue;
        var current = flavors.Count;

        for (var i = 0; i < candies.Length; i++)
        {
            if (--flavors[candies[i]] == 0)
                current -= 1;

            if (i - k >= 0 && flavors[candies[i - k]]++ == 0)
                current += 1;

            if (i >= k - 1 && result < current)
                result = current;
        }

        return result; 
    }
}