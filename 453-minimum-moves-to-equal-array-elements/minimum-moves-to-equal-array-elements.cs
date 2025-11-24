public class Solution
{
    public int MinMoves(int[] nums)
    {
        var min = nums.Min();
        return nums.Sum(num => num - min);
    }
}