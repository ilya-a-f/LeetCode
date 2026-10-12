public class Solution {
    public int[] MaxProductPair(int[] nums, int target) {
        int n = nums.Length;
        var arr = new (int val, int idx)[n];
        for (int i = 0; i < n; i++) arr[i] = (nums[i], i);
        Array.Sort(arr, (a, b) => a.val.CompareTo(b.val));

        int lo = 0, hi = n - 1;
        long bestProduct = long.MinValue;
        int bi = -1, bj = -1;

        while (lo < hi) {
            int sum = arr[lo].val + arr[hi].val;
            if (sum == target) {
                if (arr[hi].val > arr[lo].val) {
                    long product = (long)arr[lo].val * arr[hi].val;
                    if (product > bestProduct) {
                        bestProduct = product;
                        bi = arr[hi].idx; // larger value -> i
                        bj = arr[lo].idx; // smaller value -> j
                    }
                }
                lo++;
                hi--;
            } else if (sum < target) {
                lo++;
            } else {
                hi--;
            }
        }

        return new int[] { bi, bj };
    }
}