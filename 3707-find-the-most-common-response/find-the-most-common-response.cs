public class Solution
{
    public string FindCommonResponse(IList<IList<string>> responses)
    {
        var (result, resultCount) = ("", 0);
        var comparer = StringComparer.Ordinal;
        var freq = new Dictionary<string, int>(comparer);
        var unique = new HashSet<string>(comparer);

        foreach (var day in responses)
        {
            unique.Clear();

            foreach (var response in day)
            {
                if (!unique.Add(response))
                    continue;

                var f = freq[response] = freq.GetValueOrDefault(response) + 1;

                if (f > resultCount || f == resultCount &&
                    comparer.Compare(response, result) < 0)
                    (result, resultCount) = (response, f);
            }
        }

        return result;
    }
}