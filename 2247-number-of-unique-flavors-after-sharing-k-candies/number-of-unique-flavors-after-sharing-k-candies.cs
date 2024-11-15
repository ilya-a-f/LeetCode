public class Solution
{
    public int ShareCandies(int[] candies, int k)
    {
        var dict = new Dictionary<int, int>();

        foreach (var candy in candies)
            dict[candy] = dict.GetValueOrDefault(candy) + 1;

        var count = dict.Count;
        var result = int.MinValue;

        for (var i = 0; i < candies.Length; i++)
        {
            if (--dict[candies[i]] == 0)
                dict.Remove(candies[i]);

            if (i - k >= 0)
            {
                var c = candies[i - k];
                dict[c] = dict.GetValueOrDefault(c) + 1;
            }

            if (i + 1 >= k)
                result = Math.Max(result, dict.Count);
        }

        return result;
    }
}