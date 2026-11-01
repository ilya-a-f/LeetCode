public class Solution
{
    public int[] MaximumLengthOfRanges(int[] nums)
    {
        var n = nums.Length;
        var result = new int[n];
        var prev = new Stack<(int Num, int Index)>();
        var next = new Stack<(int Num, int Index)>();

        prev.Push((int.MaxValue, -1));
        next.Push((int.MaxValue, n));

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;

            while (prev.Peek().Num < nums[i])
                prev.Pop();

            while (next.Peek().Num < nums[j])
                next.Pop();

            result[i] -= prev.Peek().Index + 1;
            result[j] += next.Peek().Index;

            prev.Push((nums[i], i));
            next.Push((nums[j], j));
        }

        return result;
    }
}