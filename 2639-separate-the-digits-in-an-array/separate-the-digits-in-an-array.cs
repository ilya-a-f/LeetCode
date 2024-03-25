public class Solution
{
    public int[] SeparateDigits(int[] nums) =>
        nums.SelectMany(num => num.ToString()).Select(n => n - '0').ToArray();
}