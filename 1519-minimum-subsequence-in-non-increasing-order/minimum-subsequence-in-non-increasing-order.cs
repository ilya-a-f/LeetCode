public class Solution
{
    public IList<int> MinSubsequence(int[] nums)
    {
        var sum = nums.Sum() / 2;
        return nums.OrderDescending()
            .TakeWhile(num => (sum -= num) + num >= 0)
            .ToList();
    }
}