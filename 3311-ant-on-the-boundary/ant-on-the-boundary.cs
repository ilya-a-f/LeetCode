public class Solution
{
    public int ReturnToBoundaryCount(int[] nums)
    {
        var position = 0;
        return nums.Count(num => (position += num) is 0);
    }
}