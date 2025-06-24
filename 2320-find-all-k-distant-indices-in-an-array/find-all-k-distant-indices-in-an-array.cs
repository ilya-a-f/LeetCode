public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var result = new List<int>();

        for (int curr = 0, prev = 0; curr < nums.Length; curr++)
        {
            if (nums[curr] == key)
            {
                prev = Math.Max(prev, curr - k);
                var end = Math.Min(nums.Length, curr + k + 1);

                while (prev < end)
                    result.Add(prev++);
            }
        }

        return result;
    }
}