public class Solution
{
    public int[][] MergeArrays(int[][] nums1, int[][] nums2)
    {
        var i1 = 0;
        var i2 = 0;
        var n1 = nums1.Length;
        var n2 = nums2.Length;
        var result = new List<int[]>(n1 + n2);

        while (i1 < n1 && i2 < n2)
        {
            var (id1, val1) = nums1[i1];
            var (id2, val2) = nums2[i2];

            if (id1 == id2)
            {
                result.Add([id1, val1 + val2]);
                i1++;
                i2++;
            }
            else if (id1 < id2)
            {
                result.Add([id1, val1]);
                i1++;
            }
            else
            {
                result.Add([id2, val2]);
                i2++;
            }
        }

        while (i1 < n1)
            result.Add(nums1[i1++]);

        while (i2 < n2)
            result.Add(nums2[i2++]);

        return result.ToArray();
    }
}

public static class Extensions
{
    public static void Deconstruct<T>(this IList<T> list, out T first, out T second)
    {
        if (list.Count != 2)
            throw new Exception("Invalid input");

        first = list[0];
        second = list[1];
    }
}