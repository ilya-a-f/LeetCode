public class Solution
{
    const int size = 8 * sizeof(int);

    public int FindKOr(int[] nums, int k)
    {
        var result = 0;
        var bits = new int[size];

        foreach (var num in nums)
            for (var i = 0; i < size; i++)
                bits[i] += (num >> i) & 1;

        for (var i = 0; i < size; i++)
            result += bits[i] >= k ? 1 << i : 0;

        return result;
    }
}