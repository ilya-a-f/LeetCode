public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k) =>
    (
        from i in Enumerable.Range(0, nums.Length)
        let found = nums[i] == key
        let indexes = found ? Enumerable.Range(i - k, 2 * k + 1) : Enumerable.Empty<int>()
        from index in indexes
        where index >= 0 && index < nums.Length
        select index
    ).Distinct().Order().ToList();
}