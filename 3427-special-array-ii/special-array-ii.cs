public class Solution
{
    public bool[] IsArraySpecial(int[] nums, int[][] queries)
    {
        var prefix = new List<int>([1]);

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] % 2 != nums[i - 1] % 2)
                prefix[^1] += 1;
            else
                prefix.Add(prefix[^1] + 1);
        }

        return Array.ConvertAll(queries, query =>
        {
            var i1 = Math.Abs(prefix.BinarySearch(query[0]) + 1);
            var i2 = Math.Abs(prefix.BinarySearch(query[1]) + 1);
            return i1 == i2;
        });
    }
}