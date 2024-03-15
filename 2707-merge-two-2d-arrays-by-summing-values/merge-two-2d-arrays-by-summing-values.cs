public class Solution
{
    public int[][] MergeArrays(int[][] nums1, int[][] nums2) =>
    (
        from num in nums1.Concat(nums2)
        group num by num[0] into g
        let id = g.Key
        let val = g.Sum(n => n[1])
        orderby id
        select new[] {id, val}
    ).ToArray();
}