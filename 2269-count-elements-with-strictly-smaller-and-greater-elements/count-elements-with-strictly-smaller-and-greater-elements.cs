public class Solution
{
    public int CountElements(int[] nums)
    {
        var min = nums.Min();
        var max = nums.Max();

        if (min == max)
        {
            return 0;
        }
        
        return nums.Length -
            nums.Count(num => num == min) -
            nums.Count(num => num == max);
    }
}