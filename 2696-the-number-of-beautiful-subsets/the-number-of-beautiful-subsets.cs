public class Solution
{
    public int BeautifulSubsets(int[] nums, int k)
    {
        var result = 0;
        Array.Sort(nums);
        var current = new Dictionary<int, int>();
        TryGenerate(index: 0);
        return result - 1;

        void TryGenerate(int index)
        {
            result += 1;

            for (var i = index; i < nums.Length; i++)
            {
                if (current.GetValueOrDefault(nums[i] - k) == 0)
                {
                    current.TryAdd(nums[i], 0);
                    current[nums[i]]++;
                    TryGenerate(i + 1);
                    current[nums[i]]--;
                }
            }
        }
    }
}