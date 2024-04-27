public class Solution
{
    public int NumberOfPoints(IList<IList<int>> nums)
    {
        var result = 0;
        var number = int.MinValue;

        foreach (var car in nums.OrderBy(num => num[0]))
        {
            var beg = car[0];
            var end = car[1];

            if (number < beg)
            {
                result += 1;
                number = beg;
            }

            if (number < end)
            {
                result += end - number;
                number = end;
            }
        }

        return result;
    }
}