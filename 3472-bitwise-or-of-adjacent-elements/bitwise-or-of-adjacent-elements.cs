public class Solution
{
    public int[] OrArray(int[] nums)
    {
        return nums.Zip(nums.Skip(1), (a, b) => a | b).ToArray();
    }
}