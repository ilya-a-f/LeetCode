public class Solution
{
    static Comparison<int> Comparison =
        (a, b) => Math.Abs(a) - Math.Abs(b);

    public long MaxAlternatingSum(int[] nums)
    {
        var result = 0L;
        var middle = nums.Length / 2;
        var list = nums.OrderBy(Math.Abs).ToList();

        for (var i = 0; i < list.Count; i++)
        {
            var sign = i < middle ? -1L : +1L;
            result += sign * list[i] * list[i];
        }

        return result;
    }
}