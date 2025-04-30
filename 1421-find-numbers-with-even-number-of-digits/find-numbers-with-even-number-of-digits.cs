public class Solution
{
    public int FindNumbers(int[] nums)
    {
        var result = 0;
        foreach (var num in nums)
            result += (int)Math.Log10(num) & 1;

        return result;
    }
}