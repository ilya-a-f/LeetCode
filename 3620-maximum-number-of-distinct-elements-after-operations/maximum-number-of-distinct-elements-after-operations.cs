public class Solution
{
    public int MaxDistinctElements(int[] nums, int k)
    {
        var result = 0;
        var prev = int.MinValue;

        foreach (var num in nums.Order())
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