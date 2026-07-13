public class Solution
{
    static readonly int[] SequentialDigitsArray =
    [..
        from digits in Enumerable.Range(2, 9)
        from num in Generate(digits)
        select num
    ];

    public IList<int> SequentialDigits(int low, int high)
    {
        var from = Array.BinarySearch(SequentialDigitsArray, low);
        from = from < 0 ? ~from : from;

        var to = Array.BinarySearch(SequentialDigitsArray, high);
        to = to < 0 ? ~to : to + 1;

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