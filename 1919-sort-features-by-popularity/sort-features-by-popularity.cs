public class Solution
{
    public string[] SortFeatures(string[] features, string[] responses)
    {
        // feature name -> number of responses
        var freq = new Dictionary<string, int>();
        var featureSet = features.ToHashSet();
        var distinctSet = new HashSet<string>();
        var freqLookup = freq.GetAlternateLookup<ReadOnlySpan<char>>();
        var featureLookup = featureSet.GetAlternateLookup<ReadOnlySpan<char>>();
        var distinctLookup = distinctSet.GetAlternateLookup<ReadOnlySpan<char>>();

        foreach (var response in responses)
        {
            distinctSet.Clear();

            foreach (var range in response.AsSpan().Split(' '))
            {
                var wordSpan = response.AsSpan(range);
                if (featureLookup.Contains(wordSpan) &&
                    distinctLookup.Add(wordSpan))
                {
                    freqLookup.TryGetValue(wordSpan, out var count);
                    freqLookup[wordSpan] = count + 1;
                }
            }
        }

        return features.OrderByDescending(freq.GetValueOrDefault).ToArray();
    }
}