public class Solution
{
    public int[] FindErrorNums(int[] nums)
    {
        var rep = nums.Sum() - nums.Distinct().Sum();
        var lst = nums.Length * (nums.Length + 1) / 2 - (nums.Sum() - rep);
        return [rep, lst];
    }
}