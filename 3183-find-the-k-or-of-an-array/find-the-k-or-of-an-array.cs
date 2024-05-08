public class Solution
{
    public int FindKOr(int[] nums, int k)
    {
        var result = 0;

        for (var i = 0; i < 8 * sizeof(int); i++)
        {
            var sum = 0;
            foreach (var num in nums)
                sum += num >> i & 1;

            result |= sum >= k ? 1 << i : 0;
        }

        return result;
    }
}