public class Solution
{
    public int[] NumSmallerByFrequency(string[] queries, string[] words)
    {
        var fwords = Array.ConvertAll(words, FuncF);
        Array.Sort(fwords);

        return Array.ConvertAll(queries, query =>
        {
            var fquery = FuncF(query);
            var index = BinarySearch(fwords, fword => fquery < fword);
            return fwords.Length - index;
        });
    }

    public int FuncF(string s)
    {
        Span<int> freq = stackalloc int['z' + 1];

        foreach (var c in s)
            freq[c] += 1;

        var index = freq.IndexOfAnyExcept(0);
        return freq[index];
    }

    public int BinarySearch(int[] arr, Predicate<int> predicate)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(arr[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}