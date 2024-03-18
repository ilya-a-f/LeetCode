public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            dict[num] = dict.GetValueOrDefault(num) + 1;

            if (dict.ContainsKey(num - k))
                result += dict[num - k];

            if (dict.ContainsKey(num + k))
                result += dict[num + k];
        }

        return result;
    }
}