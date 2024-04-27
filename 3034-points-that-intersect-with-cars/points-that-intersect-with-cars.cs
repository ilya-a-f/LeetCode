public class Solution
{
    public int NumberOfPoints(IList<IList<int>> nums)
    {
        var count = 0;
        var point = int.MinValue;

        foreach (var num in nums.OrderBy(num => num[0]))
        {
            var start = num[0];
            var end = num[1];

            if (point < start)
            {
                count += 1;
                point = start;
            }

            if (point < end)
            {
                count += end - point;
                point = end;
            }
        }

        return count;
    }
}