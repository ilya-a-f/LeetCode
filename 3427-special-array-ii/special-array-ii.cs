public class Solution
{
    public bool[] IsArraySpecial(int[] nums, int[][] queries)
    {
        var prefix = new List<int>([1]);
        var prev = nums[0];

        foreach (var curr in nums.Skip(1))
        {
            if (curr % 2 != prev % 2)
                prefix[^1] += 1;
            else
                prefix.Add(prefix[^1] + 1);

            prev = curr;
        }

        return Array.ConvertAll(queries, query =>
        {
            var i1 = Math.Abs(prefix.BinarySearch(query[0]) + 1);
            var i2 = Math.Abs(prefix.BinarySearch(query[1]) + 1);
            return i1 == i2;
        });
    }
}