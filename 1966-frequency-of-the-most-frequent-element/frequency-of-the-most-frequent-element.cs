public class Solution {
    public int MaxFrequency(int[] nums, int k) {
        int n = nums.Length, ans = 1;
        if (n==1) return ans;
        // Sorting used to implement right -> left moving logic in CountUpForK function
        Array.Sort(nums);
        // Hash is used to prevent TLE while counting same number many times
        HashSet<int> hs = new HashSet<int>();
        for (int i=n-1; i>-1; i--){
            if (hs.Contains(nums[i]) ) continue;
            int curr = CountUpForK(nums, i, k);
            ans = Math.Max(ans, curr);
            hs.Add(nums[i]);
        }
        return ans;
    }

    public int CountUpForK(int[] nums, int pos, int k){
        int sum = 1; // 1 is the starting value 'cause we have to count starting value
        for (int u=pos-1; u>-1; u--){
            if (nums[pos]-nums[u]<=k) {
                sum += 1;
                k = k - (nums[pos]-nums[u]);
            }
            else break;
        }
        return sum;
    }
}