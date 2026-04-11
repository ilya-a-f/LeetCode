public class Solution
{
    public int CountDigitOccurrences(int[] nums, int digit) =>
        nums.Sum(num => num.ToString().Count(d => d - '0' == digit));
}