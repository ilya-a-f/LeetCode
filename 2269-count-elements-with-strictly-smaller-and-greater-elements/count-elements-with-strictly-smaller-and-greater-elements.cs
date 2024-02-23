public class Solution
{
    public int CountElements(int[] nums)
    {
        var min = nums.Min();
        var max = nums.Max();
     
        return nums.Count(num => min < num && num < max);
    }
}