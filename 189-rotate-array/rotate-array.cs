public class Solution
{
    public void Rotate(int[] nums, int k) => nums
        .TakeLast(k % nums.Length)
        .Concat(nums.Take(nums.Length - k % nums.Length))
        .ToArray()
        .CopyTo(nums, 0);
}