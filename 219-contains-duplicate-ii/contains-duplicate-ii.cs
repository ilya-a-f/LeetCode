public class Solution
{
    Dictionary<int, int> last = new();

    public bool ContainsNearbyDuplicate(int[] nums, int k)
    {
        var result =
            from i in Enumerable.Range(0, nums.Length)
            let num = nums[i]
            let j = last.GetValueOrDefault(num, int.MaxValue)
            let _ = last[num] = i
            select Math.Abs(i - j);
        
        return result.Any(d => d <= k);
    }
}