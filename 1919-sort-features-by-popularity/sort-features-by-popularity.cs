using static System.Runtime.InteropServices.CollectionsMarshal;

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
                ref var f = ref GetValueRefOrAddDefault(
                    freq, word, out var exists);

                if (exists && distinct.Add(word))
                    f += 1;
            }
        }

        return features.OrderByDescending(freq.GetValueOrDefault).ToArray();
    }
}