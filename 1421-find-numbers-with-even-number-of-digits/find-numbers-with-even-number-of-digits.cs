public class Solution
{
    public int FindNumbers(int[] nums) =>
        nums.Select(num => Math.Log10(num) + 1).Select(double.Truncate).Count(double.IsEvenInteger);
}