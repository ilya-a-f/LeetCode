public class Solution
{
    public int[] NumSmallerByFrequency(string[] queries, string[] words)
    {
        var fwords = Array.ConvertAll(words, F);
        Array.Sort(fwords);

        return Array.ConvertAll(queries, query =>
        {
            var fquery = F(query);
            var index = BinarySearch(fwords, fword => fquery < fword);
            return fwords.Length - index;
        });
    }

    public int F(string s)
    {
        Span<int> freq = stackalloc int['z' - 'a' + 1];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        foreach (var f in freq)
            if (f != 0)
                return f;

        return 0;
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