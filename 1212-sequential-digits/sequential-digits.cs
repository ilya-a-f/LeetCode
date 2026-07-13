public class Solution
{
    static readonly int[] SequentialDigitsArray =
    [..
        from digits in Enumerable.Range(1, 9)
        from num in Generate(digits)
        select num
    ];

    public IList<int> SequentialDigits(int low, int high)
    {
        var from = Array.BinarySearch(SequentialDigitsArray, low);
        var to = Array.BinarySearch(SequentialDigitsArray, high);
        from = from < 0 ? ~from : from;
        to = Math.Abs(to + 1);
        return SequentialDigitsArray[from..to];
    }

    public static IEnumerable<int> Generate(int digits)
    {
        for (var i = 1; i <= 10 - digits; i++)
        {
            var num = 0;

            for (var d = 0; d < digits; d++)
                num = num * 10 + i + d;

            yield return num;
        }
    }
}