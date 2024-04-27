public class Solution
{
    public int IncremovableSubarrayCount(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        for (var j = i; j < nums.Length; j++)
        {
            var arr = CheckArray(nums, i, j);
            var flag = arr.Skip(1).Zip(arr).All(p => p.First > p.Second);            
            result += flag ? 1 : 0;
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