public class Solution
{
    public string[] SortFeatures(string[] features, string[] responses)
    {
        // feature name -> number of responses
        var freq = features.ToDictionary(f => f, f => 0);
        var distinct = new HashSet<string>();
        var freqLookup = freq.GetAlternateLookup<ReadOnlySpan<char>>();
        var distinctLookup = distinct.GetAlternateLookup<ReadOnlySpan<char>>();

        foreach (var response in responses)
        {
            distinct.Clear();

            foreach (var range in response.AsSpan().Split(' '))
            {
                var word = response.AsSpan(range);

                if (freqLookup.TryGetValue(word, out var f) &&
                    distinctLookup.Add(word))
                    freqLookup[word] = ++f;
            }
        }

        return features.OrderByDescending(freq.GetValueOrDefault).ToArray();
    }
}