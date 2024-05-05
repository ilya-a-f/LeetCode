public class Solution
{
    public bool KLengthApart(int[] nums, int k)
    {
        var ones = Enumerable.Range(0, nums.Length).Where(i => nums[i] == 1).ToList();
        return ones.Skip(1).Zip(ones).All(p => p.First - p.Second > k);
    }
}