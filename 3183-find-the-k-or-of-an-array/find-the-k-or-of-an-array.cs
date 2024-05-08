public class Solution
{
    public int FindKOr(int[] nums, int k)
    {
        var size = 8 * sizeof(int);
        var bits = new int[size];

        foreach (var num in nums)
            for (var i = 0; i < size; i++)
                bits[i] += num >> i & 1;

        var result = 0;
        for (var i = 0; i < size; i++)
            result += bits[i] >= k ? 1 << i : 0;

        return result;
    }
}