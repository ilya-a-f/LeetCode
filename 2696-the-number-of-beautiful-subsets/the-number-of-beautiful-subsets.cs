public class Solution
{
    public int BeautifulSubsets(int[] nums, int k)
    {
        Array.Sort(nums);

        var result = 0;
        var dict = new Dictionary<int, int>();
        TryGenerate(index: 0);
        return result;

        void TryGenerate(int index)
        {
            for (var i = index; i < nums.Length; i++)
            {
                if (dict.GetValueOrDefault(nums[i] - k) == 0)
                {
                    dict.TryAdd(nums[i], 0);
                    dict[nums[i]] += 1;
                    TryGenerate(i + 1);
                    dict[nums[i]] -= 1;
                    result += 1;
                }
            }
        }
    }
}