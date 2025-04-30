public class Solution
{
    public int FindNumbers(int[] nums) =>
        nums.Count(num => int.IsOddInteger((int)Math.Log10(num)));
}