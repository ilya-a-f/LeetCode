public class Solution
{
    public int MaxSum(int[] nums) => nums.Max() switch
    {
        var max when max < 0 => max,
        _ => nums.Distinct().Where(int.IsPositive).Sum(),
    };        
}