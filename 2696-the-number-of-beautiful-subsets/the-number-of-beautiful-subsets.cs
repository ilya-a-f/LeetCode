public class Solution
{
    public int BeautifulSubsets(int[] nums, int k)
    {
        var result = 0;
        Array.Sort(nums);
        var current = new Dictionary<int, int>();
        return CountSubsets(0) - 1;

        int CountSubsets(int index)
        {
            var result = 1;

            for (var i = index; i < nums.Length; i++)
            {
                var num = nums[i];
                if (current.GetValueOrDefault(num - k) == 0)
                {
                    current[num] = current.GetValueOrDefault(num) + 1;
                    result += CountSubsets(i + 1);
                    current[nums[i]] -= 1;
                }
            }

            return result;
        }
    }
}