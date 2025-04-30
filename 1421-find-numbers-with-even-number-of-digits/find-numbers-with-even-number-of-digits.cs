public class Solution
{
    public int FindNumbers(int[] nums) =>
        nums.Count(num => int.IsEvenInteger((int)Math.Log10(num) + 1));
}