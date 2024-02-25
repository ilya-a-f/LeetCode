public class Solution
{
    public int[] FindErrorNums(int[] nums)
    {
        var sum = nums.Distinct().Sum();

        return
        [
            nums.Sum() - sum,
            nums.Length * (nums.Length + 1) / 2 - sum
        ];
    }
}