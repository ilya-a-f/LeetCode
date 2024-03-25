public class Solution
{
    public int[] SeparateDigits(int[] nums) =>
        string.Concat(nums).Select(n => n - '0').ToArray();
}