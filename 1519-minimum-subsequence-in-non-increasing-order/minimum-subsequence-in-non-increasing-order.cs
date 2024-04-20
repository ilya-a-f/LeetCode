public class Solution
{
    public IList<int> MinSubsequence(int[] nums)
    {
        var s = nums.Sum() / 2;
        return nums.OrderDescending().TakeWhile(n => (s -= n) + n >= 0).ToList();
    }
}