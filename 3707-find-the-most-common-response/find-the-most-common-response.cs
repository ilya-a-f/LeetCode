public class Solution
{
    public string FindCommonResponse(IList<IList<string>> responses)
    {
        var freq = new Dictionary<string, int>();
        var result = "";
        freq[result] = 0;

        foreach (var response in responses)
        foreach (var unique in response.Distinct())
        {
            freq[unique] = freq.GetValueOrDefault(unique) + 1;

            if (freq[unique] > freq[result] ||
                freq[unique] == freq[result] &&
                unique.CompareTo(result) < 0)
                result = unique;
        }

        return result;
    }
}