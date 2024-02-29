public class Solution
{
    public bool ContainsNearbyDuplicate(int[] nums, int k)
    {
        var last = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            var num = nums[i];

            if (last.ContainsKey(num) && (i - last[num] <= k))
            {
                return true;
            }

            last[num] = i;
        }

        return false;
    }
}