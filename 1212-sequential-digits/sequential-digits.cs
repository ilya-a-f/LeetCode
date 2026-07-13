public class Solution
{
    static readonly List<int> SequentialDigitsCache = new();

    static Solution()
    {
        for (var digits = 2; digits <= 9; digits++)
        for (var fst = 1; fst <= 10 - digits; fst++)
        {
            var num = 0;

            for (var i = 0; i < digits; i++)
                num = num * 10 + fst + i;

            SequentialDigitsCache.Add(num);
        }
    }

    public IList<int> SequentialDigits(int low, int high)
    {
        var from = SequentialDigitsCache.BinarySearch(low);
        from = from < 0 ? ~from : from;

        var to = SequentialDigitsCache.BinarySearch(high);
        to = to < 0 ? ~to : to + 1;

        return SequentialDigitsCache[from..to];
    }
}