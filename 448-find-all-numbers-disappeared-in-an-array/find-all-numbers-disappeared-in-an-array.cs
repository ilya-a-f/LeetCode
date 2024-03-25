public class Solution
{
    public IList<int> FindDisappearedNumbers(int[] nums)
    {
        Array.ForEach(nums, num =>
            nums[Math.Abs(num) - 1] = int.CopySign(nums[Math.Abs(num) - 1], -1));

        return Enumerable.Range(1, nums.Length)
            .Where(i => nums[i - 1] > 0).ToList();
    }
}