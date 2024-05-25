public class Solution
{
    public bool[] IsArraySpecial(int[] nums, int[][] queries)
    {
        var lengths = CalcPrefix(nums);
        return Array.ConvertAll(queries, query =>
        {
            var i = BinarySearch(lengths, query[0]);
            var j = BinarySearch(lengths, query[1]);
            return i == j;
        });
    }

    public int BinarySearch(int[] arr, int target)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (target < arr[mid])
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }

    public int[] CalcPrefix(int[] nums)
    {
        var prefix = new List<int>([1]);

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i - 1] % 2 != nums[i] % 2)
                prefix[^1] += 1;
            else
                prefix.Add(prefix[^1] + 1);
        }

        //Console.WriteLine(string.Join(", ", prefix));
        return prefix.ToArray();
    }
}