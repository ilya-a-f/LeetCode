public class Solution
{
    public int FindNonMinOrMax(int[] nums)
    {
        var min = nums.Min();
        var max = nums.Max();
        return nums.FirstOrDefault(num => num != min && num != max, -1);
    }
}