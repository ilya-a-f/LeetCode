public class Solution
{
    public int BeautifulSubsets(int[] nums, int k)
    {
        var result = 0;
        Array.Sort(nums);
        var current = new Dictionary<int, int>();
        TryGenerate(index: 0);
        return result;

        void TryGenerate(int index)
        {
            for (var i = index; i < nums.Length; i++)
            {
                var num = nums[i];
                if (current.GetValueOrDefault(num - k) == 0)
                {
                    result += 1;
                    current[num] = current.GetValueOrDefault(num) + 1;
                    TryGenerate(i + 1);
                    if (--current[num] == 0)
                        current.Remove(num);
                }
            }
        }
    }
}