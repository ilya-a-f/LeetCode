public class Solution
{
    public int SumOfGoodNumbers(int[] nums, int k) =>
        nums.Where((num, i) =>
            num > nums.ElementAtOrDefault(i - k) &&
            num > nums.ElementAtOrDefault(i + k))
        .Sum();
}