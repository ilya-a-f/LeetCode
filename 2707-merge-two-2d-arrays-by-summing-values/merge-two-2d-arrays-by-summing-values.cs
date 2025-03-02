public class Solution
{
    public int[][] MergeArrays(int[][] nums1, int[][] nums2)
    {
        var i1 = 0;
        var i2 = 0;
        var result = new List<int[]>();

        while (i1 < nums1.Length && i2 < nums2.Length)
        {
            var (id1, val1) = nums1[i1];
            var (id2, val2) = nums2[i2];

            switch (id1.CompareTo(id2))
            {
                case 0: // id1 == id2
                    result.Add([id1, val1 + val2]);
                    i1 += 1;
                    i2 += 1;
                    break;

                case < 0: // id1 < id2
                    result.Add([id1, val1]);
                    i1 += 1;
                    break;

                case > 0: // id1 > id2
                    result.Add([id2, val2]);
                    i2 += 1;
                    break;
            }
        }

        while (i1 < nums1.Length)
            result.Add(nums1[i1++]);

        while (i2 < nums2.Length)
            result.Add(nums2[i2++]);

        return result.ToArray();
    }
}

public static class Extensions
{
    public static void Deconstruct<T>(this T[] arr, out T first, out T second)
    {
        first = arr[0];
        second = arr[1];
    }
}