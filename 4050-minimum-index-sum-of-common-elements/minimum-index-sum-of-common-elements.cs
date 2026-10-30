public class Solution {
    public int MinimumSum(int[] nums1, int[] nums2) {
        var leastIndexForNums1 = new Dictionary<int, int>();
        for (int i = nums1.Length - 1; i >= 0; i--)
        {
            if (!leastIndexForNums1.ContainsKey(nums1[i]))
                leastIndexForNums1.Add(nums1[i], i);
            leastIndexForNums1[nums1[i]] = i;
        }

        var MinSum = int.MaxValue;
        for (int i = 0; i < nums2.Length; i++)
        {
            if (leastIndexForNums1.ContainsKey(nums2[i]))
            {
                MinSum = Math.Min(leastIndexForNums1[nums2[i]] + i, MinSum);
            }
        }

        return MinSum == int.MaxValue ? -1 : MinSum;
    }
}