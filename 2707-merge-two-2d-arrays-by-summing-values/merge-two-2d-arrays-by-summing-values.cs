public class Solution
{
    public int[][] MergeArrays(int[][] nums1, int[][] nums2) =>
    (
        from num in nums1.Concat(nums2)
        group num by num[0] into gr
        orderby gr.Key
        select new[] {gr.Key, gr.Sum(num => num[1])}
    ).ToArray();
}