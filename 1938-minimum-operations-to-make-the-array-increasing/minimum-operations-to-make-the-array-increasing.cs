public class Solution
{
    public int MinOperations(int[] nums)
    {
        var prev = nums.First();
        return nums.Skip(1).Sum(num => (prev = Math.Max(prev + 1, num)) - num);
    }
}