public class Solution
{
    public int[] ElementInNums(int[] nums, int[][] queries)
    {
        var n = nums.Length;
        var m = queries.Length;
        var result = new int[m];

        for (var i = 0; i < m; i++)
        {
            var time  = queries[i][0];
            var index = queries[i][1];

            time %= n * 2;
            var beg = time < n ? time : 0;
            var end = time < n ? n : time - n;

            if (index + beg < end)
                result[i] = nums[index + beg];
            else
                result[i] = -1;
        }

        return result;
    }
}