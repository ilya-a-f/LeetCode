public class Solution
{
    public bool[] IsArraySpecial(int[] nums, int[][] queries)
    {
        var indexes = new List<int>();

        for (var i = 1; i < nums.Length; i++)
            if (nums[i] % 2 == nums[i - 1] % 2)
                indexes.Add(i);
        //indexes.Add(nums.Length);

        //Console.WriteLine(string.Join(",", indexes));

        return Array.ConvertAll(queries, query =>
        {
            var i1 = Math.Abs(indexes.BinarySearch(query[0]) + 1);
            var i2 = Math.Abs(indexes.BinarySearch(query[1]) + 1);
            return i1 == i2;
        });
    }
}