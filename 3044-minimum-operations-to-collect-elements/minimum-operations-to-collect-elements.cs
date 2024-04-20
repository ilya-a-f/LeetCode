public class Solution
{
    public int MinOperations(IList<int> nums, int k)
    {
        var collection = new HashSet<int>();

        for (var i = 1; i <= nums.Count; i++)
        {
            if (nums[^i] <= k)
                collection.Add(nums[^i]);

            if (collection.Count == k)
                return i;            
        }

        throw new Exception("Unreachable code");
    }
}