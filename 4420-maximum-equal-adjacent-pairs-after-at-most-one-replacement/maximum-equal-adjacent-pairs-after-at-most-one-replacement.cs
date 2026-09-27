public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var pairs = 0;
        var dict = new Dictionary<(int F, int S), int>();

        for (var i = 1; i < nums.Length; i++)
        {
            var pair = (nums[i - 1], nums[i]);
            dict[pair] = dict.GetValueOrDefault(pair) + 1;
            pairs += nums[i - 1] == nums[i] ? 1 : 0;
        }

        var result = pairs;
        
        //var max1 = 0;
        //var max2 = 0;

        foreach (var (pair, count) in dict)
        {
            if (pair.F == pair.S)
                continue;
            
            //max2 = Math.Max(max2, Math.Min(max1, count));
            //max1 = Math.Max(max1, count);

            var candidate = count;
            candidate += dict.GetValueOrDefault((pair.S, pair.F));
            result = Math.Max(result, candidate + pairs);
        }

        return result;
    }
}