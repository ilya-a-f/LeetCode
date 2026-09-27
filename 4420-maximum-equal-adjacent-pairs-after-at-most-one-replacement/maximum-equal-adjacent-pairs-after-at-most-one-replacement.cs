public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var pairs = 0;
        var result = 0;
        var dict = new Dictionary<(int F, int S), int>();

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
            {
                pairs += 1;
                continue;

            }

            var pair = (nums[i], nums[i - 1]);
            var count = dict[pair] = dict.GetValueOrDefault(pair) + 1;
            var reversePair = (nums[i - 1], nums[i]);
            var reverseCount = dict.GetValueOrDefault(reversePair);
            result = Math.Max(result, count + reverseCount);
        }

        return result + pairs;
    }
}