public class Solution
{
    public int NumberOfPoints(IList<IList<int>> nums)
    {
        var result = 0;
        var current = int.MinValue;

        foreach (var num in nums.OrderBy(num => num[0]))
        {
            var start = num[0];
            var end = num[1];

            if (current < start)
            {
                result += 1;
                current = start;
            }

            if (current < end)
            {
                result += end - current;
                current = end;
            }
        }

        return result;
    }
}