public class Solution
{
    public int[] ElementInNums(int[] nums, int[][] queries)
    {
        var n = nums.Length;
        var ans = new int[queries.Length];

        for (var i = 0; i < queries.Length; i++)
        {
            var time  = queries[i][0];
            var index = queries[i][1];

            time %= n * 2;
            var beg = time < n ? time : 0;
            var end = time < n ? n : time - n;

            index += beg;
            ans[i] = index < end ? nums[index] : -1;
        }

        return ans;
    }
}