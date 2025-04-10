public class Solution
{
    public int MinOperations(int[] nums)
    {
        var prev = int.MinValue;
        return nums.Sum(num => (prev = Math.Max(prev + 1, num)) - num);
    }
}