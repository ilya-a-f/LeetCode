public class Solution
{
    public int LargestInteger(int[] nums, int k)
    {
        var isUnique = new Dictionary<int, bool>();

        foreach (var num in nums)
            isUnique[num] = !isUnique.ContainsKey(num);

        var almostMissing = k switch
        {
            _ when k == nums.Length => nums,
            _ when k == 1 => nums.Where(num => isUnique[num]),
            _ => new int[] { nums[0], nums[^1] }.Where(num => isUnique[num]),
        };

        return almostMissing.DefaultIfEmpty(-1).Max();
    }
}