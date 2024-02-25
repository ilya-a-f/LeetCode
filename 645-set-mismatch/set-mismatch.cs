public class Solution
{
    public int[] FindErrorNums(int[] nums)
    {
        var sum = nums.Distinct().Sum();
        var rep = nums.Sum() - sum;
        var lst = nums.Length * (nums.Length + 1) / 2 - sum;
        return [rep, lst];
    }
}