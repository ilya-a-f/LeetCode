public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var result = 0;
        var d = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            result += d.GetValueOrDefault(num - k);
            result += d.GetValueOrDefault(num + k);
            d[num]  = d.GetValueOrDefault(num) + 1;
        }

        return result;
    }
}