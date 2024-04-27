public class Solution
{
    public int NumberOfPoints(IList<IList<int>> nums)
    {
        var result = 0;
        var position = int.MinValue;

        foreach (var car in nums.OrderBy(num => num[0]))
        {
            var start = car[0];
            if (position < start)
            {
                result += 1;
                position = start;
            }

            var end = car[1];
            if (position < end)
            {
                result += end - position;
                position = end;
            }
        }

        return result;
    }
}