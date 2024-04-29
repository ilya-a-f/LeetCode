public class Solution
{
    public int FindNonMinOrMax(int[] nums)
    {
        if (nums.Length < 3)
            return -1;

        var buf = nums[..3];
        Array.Sort(buf);
        return buf[1];
    }
}