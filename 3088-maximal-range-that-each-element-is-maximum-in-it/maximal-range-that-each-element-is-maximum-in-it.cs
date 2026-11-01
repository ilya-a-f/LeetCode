public class Solution
{
    public int[] MaximumLengthOfRanges(int[] nums)
    {
        var n = nums.Length;
        var result = new int[n];
        var left = new Stack<(int Num, int Index)>();
        var right = new Stack<(int Num, int Index)>();

        left.Push((int.MaxValue, -1));
        right.Push((int.MaxValue, n));

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;

            while (left.Peek().Num < nums[i])
                left.Pop();

            while (right.Peek().Num < nums[j])
                right.Pop();

            result[i] -= left.Peek().Index + 1;
            result[j] += right.Peek().Index;

            left.Push((nums[i], i));
            right.Push((nums[j], j));
        }

        return result;
    }
}