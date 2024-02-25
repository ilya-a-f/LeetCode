public class Solution
{
    public int[] FindErrorNums(int[] nums)
    {
        var sum = new HashSet<int>(nums).Sum();
        var rep = nums.Sum() - sum;
        var lst = nums.Length * (nums.Length + 1) / 2 - sum;
        return [rep, lst];
    }
}