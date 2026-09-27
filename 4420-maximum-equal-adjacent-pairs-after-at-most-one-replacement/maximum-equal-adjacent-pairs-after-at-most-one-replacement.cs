public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var pairs = 0;
        var dict = new Dictionary<(int F, int S), int>();

        for (var i = 1; i < nums.Length; i++)
        {
            var pair = (nums[i - 1], nums[i]);

            if (nums[i - 1] == nums[i])
                pairs += 1;
            else
                dict[pair] = dict.GetValueOrDefault(pair) + 1;
        }

        var result = pairs;

        foreach (var (pair, count) in dict)
        {
            var candidate = count;
            candidate += dict.GetValueOrDefault((pair.S, pair.F));
            result = Math.Max(result, candidate + pairs);
        }

        return result;
    }
}