public class Solution
{
    public int NumOfPairs(string[] nums, string target)
    {
        var result = 0;
        var dict = new Dictionary<string, int>();

        foreach (var num in nums)
        {
            if (target.EndsWith(num))
            {
                var pair = target[..^num.Length];
                result += dict.GetValueOrDefault(pair);
            }

            if (target.StartsWith(num))
            {
                var pair = target[num.Length..];
                result += dict.GetValueOrDefault(pair);
            }

            dict[num] = dict.GetValueOrDefault(num) + 1;
        }

        return result;
    }
}