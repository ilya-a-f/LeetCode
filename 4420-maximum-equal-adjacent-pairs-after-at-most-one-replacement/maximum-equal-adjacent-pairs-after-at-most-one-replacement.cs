public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var pairs = 0;
        var result = 0;
        var dict = new Dictionary<(int F, int S), int>();

        for (var i = 1; i < nums.Length; i++)
        {
            var pair = (nums[i], nums[i - 1]);

            if (nums[i] != nums[i - 1])
                dict[pair] = dict.GetValueOrDefault(pair) + 1;
            else
                pairs += 1;
        }

        foreach (var (pair, count) in dict)
        {
            var reverse = dict.GetValueOrDefault((pair.S, pair.F));
            result = Math.Max(result, count + reverse);
        }

        return result + pairs;
    }
}