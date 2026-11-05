public class Solution
{
    public string FindCommonResponse(IList<IList<string>> responses)
    {
        var comparer = StringComparer.Ordinal;
        var freq = new Dictionary<string, int>(comparer);
        var result = "";
        freq[result] = 0;

        foreach (var response in responses)
        foreach (var unique in response.Distinct(comparer))
        {
            freq[unique] = freq.GetValueOrDefault(unique) + 1;

            if (freq[unique] > freq[result] ||
                freq[unique] == freq[result] &&
                comparer.Compare(unique, result) < 0)
                result = unique;
        }

        return result;
    }
}