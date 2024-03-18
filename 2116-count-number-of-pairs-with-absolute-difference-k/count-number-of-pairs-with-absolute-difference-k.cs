public class Solution
{
    public int CountKDifference(int[] nums, int k) =>
        nums.Sum(num => nums.Count(n => n == num - k || n == num + k)) / 2;
}