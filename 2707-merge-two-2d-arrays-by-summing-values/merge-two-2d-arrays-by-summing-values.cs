public class Solution
{
    public int[][] MergeArrays(int[][] nums1, int[][] nums2)
    {
        var buffer = new int[1001];
        foreach (var num in nums1)
            buffer[num[0]] += num[1];

        var len = nums1.Length;   
        foreach (var num in nums2)
        {
            if (buffer[num[0]] == 0)
                len += 1;

            buffer[num[0]] += num[1];
        }

        var result = new int[len][];
        var write = 0;
        for (var i = 0; i < buffer.Length; i++)
        {
            if (buffer[i] != 0)
                result[write++] = [i, buffer[i]];

        }

        return result;
    }
}