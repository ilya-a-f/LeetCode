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
                if (freq.ContainsKey(word) &&
                    distinct.Add(word))
                    freq[word] += 1;
            }
        }

        return features.OrderByDescending(freq.GetValueOrDefault).ToArray();
    }
}