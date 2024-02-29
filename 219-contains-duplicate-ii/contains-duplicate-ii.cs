public class Solution
{
    Dictionary<int, int> last = new();

    public bool ContainsNearbyDuplicate(int[] nums, int k) =>
        Enumerable.Range(0, nums.Length).Any(i =>
        {
            var num = nums[i];

            if (last.ContainsKey(nums[i]) && i - last[num] <= k)            
            {
                return true;
            }
            
            last[num] = i;
            return false;
        });
}