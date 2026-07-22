public class Solution
{
    public int BeautifulSubsets(int[] nums, int k)
    {
        var result = 0;
        Array.Sort(nums);
        var current = new Dictionary<int, int>();
        Generate(index: 0);
        return result - 1;

        void Generate(int index)
        {
            if (index == nums.Length)
            {
                result += 1;
                return;
            }

            if (current.GetValueOrDefault(nums[index] - k) == 0)
            {
                current.TryAdd(nums[index], 0);
                current[nums[index]]++;
                Generate(index + 1);
                current[nums[index]]--;
            }

            Generate(index + 1);
        }
    }
}