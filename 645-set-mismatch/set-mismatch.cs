public class Solution
{
    public int[] FindErrorNums(int[] nums)
    {
        var sum = nums.Distinct().Sum();
        var rep = nums.Sum() - sum;
        var lst = Enumerable.Range(1, nums.Length).Sum() - sum;
        return [rep, lst];
    }
}