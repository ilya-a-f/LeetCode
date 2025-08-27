public class Solution
{
    public int MaximumMatchingIndices(int[] nums1, int[] nums2)
    {
        var length = nums1.Length;
        var shifts = new int[length];
        var lookup = Enumerable
            .Range(0, length)
            .ToLookup(i => nums1[i]);

        for (var i = 0; i < length; i++)
        {
            foreach (var j in lookup[nums2[i]])
            {
                shifts[(i - j + length) % length] += 1;
            }
        }

        return shifts.Max();
    }
}