public class Solution
{
    public int FindNumbers(int[] nums) =>
        nums.Sum(num => (int)Math.Log10(num) & 1);
}