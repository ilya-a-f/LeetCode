public class Solution
{
    public int MaxDivScore(int[] nums, int[] divisors) =>
        divisors.MaxBy(divisor => (nums.Count(num => num % divisor == 0), -divisor));
}