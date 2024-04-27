public class Solution
{
    public int ReturnToBoundaryCount(int[] nums, int position = 0) =>
        nums.Count(num => (position += num) == 0);
}