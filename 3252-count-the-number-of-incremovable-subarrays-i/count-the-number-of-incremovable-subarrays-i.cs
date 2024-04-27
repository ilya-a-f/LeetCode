public class Solution
{
    public int IncremovableSubarrayCount(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        for (var j = i; j < nums.Length; j++)
        {
            var flag = true;
            var prev = int.MinValue;
            foreach (var num in CheckArray(nums, i, j))
            {
                flag &= prev < (prev = num);
                if (!flag) break;
            }
            
            if (flag)
                result += 1;
        }

        return result;
    }

    public IEnumerable<int> CheckArray(int[] nums, int start, int end)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (i >= start && i <= end)
                continue;
            else
                yield return nums[i];
        }
    }
}