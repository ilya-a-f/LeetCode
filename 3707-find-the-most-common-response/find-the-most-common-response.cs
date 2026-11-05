public class Solution
{
    public string FindCommonResponse(IList<IList<string>> responses)
    {
        var (result, resultCount) = ("", 0);
        var comparer = StringComparer.Ordinal;
        var freq = new Dictionary<string, int>(comparer);

        foreach (var response in responses)
        foreach (var unique in new HashSet<string>(response, comparer))
        {
            var f = freq[unique] = freq.GetValueOrDefault(unique) + 1;

            if (f > resultCount || f == resultCount &&
                comparer.Compare(unique, result) < 0)
                (result, resultCount) = (unique, f);
        }

        return result;
    }
}