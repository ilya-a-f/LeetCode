public class Solution
{
    public string[] SortFeatures(string[] features, string[] responses)
    {
        // feature name -> number of responses
        var freq = features.ToDictionary(f => f, f => 0);
        var distinct = new HashSet<string>();

        foreach (var response in responses)
        {
            distinct.Clear();

            foreach (var word in response.Split())
            {
                if (freq.TryGetValue(word, out var f) &&
                    distinct.Add(word))
                    freq[word] = ++f;
            }
        }

        return features.OrderByDescending(freq.GetValueOrDefault).ToArray();
    }
}