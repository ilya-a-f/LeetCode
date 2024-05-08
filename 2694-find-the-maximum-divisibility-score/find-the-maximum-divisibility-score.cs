public class Solution
{
    public int MaxDivScore(int[] nums, int[] divisors) =>
        divisors.Distinct().MaxBy(div => (nums.Count(num => num % div == 0), -div));
}