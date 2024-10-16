public class Solution
{
    public int[] SmallestSubarrays(int[] nums)
    {
        var lengths = new int[nums.Length];
        var indexes = new int[sizeof(int) * 8];

        for (var i = nums.Length - 1; i >= 0; i--)
        for (int j = 0; j < indexes.Length; j++)
        {
            if ((nums[i] & 1 << j ) != 0)
                indexes[j] = i;

            lengths[i] = Math.Max(lengths[i], indexes[j] - i + 1);
            lengths[i] = Math.Max(lengths[i], 1);
        }

        return lengths;
    }
}