public class Solution
{
    public int[] FindIntersectionValues(int[] nums1, int[] nums2)
    {
        var set1 = new HashSet<int>(nums1);
        var set2 = new HashSet<int>(nums2);

        var res1 = nums1.Count(num => set2.Contains(num));
        var res2 = nums2.Count(num => set1.Contains(num));

        return [res1, res2]
        ;
    }
}