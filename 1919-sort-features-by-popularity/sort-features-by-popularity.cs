public class Solution
{
    public string[] SortFeatures(string[] features, string[] responses)
    {
        // feature name -> number of responses
        var freq = new Dictionary<string, int>();
        var featureSet = features.ToHashSet();
        var distinct = new HashSet<string>();

        foreach (var response in responses)
        {
            distinct.Clear();

            foreach (var word in response.Split())
            {
                if (featureSet.Contains(word) &&
                    distinct.Add(word))
                    freq[word] = freq.GetValueOrDefault(word) + 1;
            }
        }

        return features.OrderByDescending(freq.GetValueOrDefault).ToArray();
    }
}