public class Solution
{
    public int NumberOfPoints(IList<IList<int>> nums)
    {
        var result = 0;
        var position = int.MinValue;

        foreach (var car in nums.OrderBy(num => num[0]))
        {
            if (car is [var start, var end])
            {
                if (position < start)
                {
                    position = start;
                    result += 1;
                }

                if (position <= end)
                {
                    result += end - position;
                    position = end;
                }
            }
            else
                throw new InvalidOperationException();
        }

        return result;
    }
}