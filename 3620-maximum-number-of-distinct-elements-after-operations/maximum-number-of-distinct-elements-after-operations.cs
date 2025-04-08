public class Solution
{
    public int MaxDistinctElements(int[] nums, int k)
    {
        Array.Sort(nums);
        var prev = int.MinValue;
        var result = 0;

        foreach (var num in nums)
        {
            var next = Math.Max(prev + 1, num - k);

            if (next <= num + k)
            {
                result += 1;
                prev = next;
            }
        }

        return result;
    }
}