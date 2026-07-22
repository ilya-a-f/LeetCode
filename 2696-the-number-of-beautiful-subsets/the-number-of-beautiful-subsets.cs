public class Solution
{
    public int BeautifulSubsets(int[] nums, int k)
    {
        var result = 0;
        Array.Sort(nums);
        var dict = new Dictionary<int, int>();
        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            for (var i = index; i < nums.Length; i++)
            {
                var num = nums[i];
                if (dict.GetValueOrDefault(num - k) == 0)
                {
                    result += 1;
                    dict.TryAdd(num, 0);
                    dict[num] += 1;
                    Generate(i + 1);
                    dict[num] -= 1;
                }
            }
        }
    }
}