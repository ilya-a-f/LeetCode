public class Solution
{
    public int FindNonMinOrMax(int[] nums) 
    {
        var max = int.MinValue;
        var mid = int.MinValue;
        var min = int.MaxValue;

        foreach (var num in nums)
        {
            mid = Math.Max(mid, Math.Min(max, num));
            max = Math.Max(max, num);
            min = Math.Min(min, num);
        }

        return mid != min && mid != max && max != min ? mid : -1;
    }
}