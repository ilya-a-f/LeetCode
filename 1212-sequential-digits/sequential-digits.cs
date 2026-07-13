public class Solution
{
    public IList<int> SequentialDigits(int low, int high)
    {
        var result = new List<int>();

        for (var digits = 1; digits <= 9; digits++)
        foreach (var num in Generate(digits))
        {
            if (low <= num && num <= high)
                result.Add(num);
        }

        return result;
    }

    public IEnumerable<int> Generate(int digits)
    {
        var num = 0;

        for (var i = 1; i <= 9; i++)
        {
            num = 0;
            var count = 10 - i;
            if (count < digits)
                continue;

            for (var d = 0; d < Math.Min(count, digits); d++)
            {
                num = num * 10 + i + d;
            }

            yield return num;
        }
    }
}