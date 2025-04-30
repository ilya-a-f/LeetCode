public class Solution
{
    public int FindNumbers(int[] nums)
    {
        return nums.Select(Convert.ToDouble).Select(Math.Log10).Select(Math.Floor).Count(double.IsOddInteger);
    }
}