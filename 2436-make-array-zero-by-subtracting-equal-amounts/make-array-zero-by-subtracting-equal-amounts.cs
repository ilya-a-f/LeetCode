public class Solution
{
    public int MinimumOperations(int[] nums)
    {
        var total = 0;
        var result = 0;
        Array.Sort(nums);

        foreach (var num in nums)
        {
            var diff = num - total;
            total += diff;
            result += diff > 0 ? 1 : 0;
        }

        return result;
    }
}