public class Solution
{
    public int[] ElementInNums(int[] nums, int[][] queries)
    {
        var n = nums.Length;
        var m = queries.Length;
        var result = new int[m];

        for (var i = 0; i < m; i++)
        {
            var time = queries[i][0];
            var index = queries[i][1];
            var (div, rem) = int.DivRem(time, n);
            var beg = int.IsEvenInteger(div) ? rem : 0;
            var end = int.IsEvenInteger(div) ? n : rem;

            if (beg + index < end)
                result[i] = nums[beg + index];
            else
                result[i] = -1;
        }

        return result;
    }
}