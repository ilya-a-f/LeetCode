public class Solution
{
    public IList<int> MinSubsequence(int[] nums)
    {
        var sum = nums.Sum() / 2;
        return nums
            .OrderDescending()
            .TakeWhile(num => sum >= 0)
            .Select(num => (sum -= num, num).Item2)
            .ToList();
    }
}