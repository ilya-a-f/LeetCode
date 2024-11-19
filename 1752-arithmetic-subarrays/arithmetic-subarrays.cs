public class Solution
{
    public IList<bool> CheckArithmeticSubarrays(int[] nums, int[] l, int[] r)
    {
        var m = l.Length;
        var result = new bool[m];

        for (var i = 0; i < m; i++)
        {
            var beg = l[i];
            var end = r[i] + 1;
            var arr = nums[beg..end];

            Array.Sort(arr);
            var diff = arr[1] - arr[0];
            var prev = arr[0] - diff;
            result[i] = arr.All(num => num == (prev += diff));
        }

        return result;
    }
}