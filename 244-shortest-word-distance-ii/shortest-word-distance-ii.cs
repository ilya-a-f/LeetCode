using static System.Runtime.InteropServices.CollectionsMarshal;

public class WordDistance
{
    Dictionary<string, List<int>> dict = [];

    public WordDistance(string[] wordsDict)
    {
        for (var i = 0; i < wordsDict.Length; i++)
        {
            if (!dict.TryGetValue(wordsDict[i], out var indices))
                dict[wordsDict[i]] = indices = new();
            
            indices.Add(i);
        }
    }

    public int Shortest(string word1, string word2)
    {
        var minDistance = int.MaxValue;
        var span1 = AsSpan(dict[word1]);
        var span2 = AsSpan(dict[word2]);

        while (!span1.IsEmpty && !span2.IsEmpty)
        {
            var distance = Math.Abs(span1[0] - span2[0]);
            minDistance = Math.Min(distance, minDistance);

            if (span1[0] < span2[0])
                span1 = span1[1..];
            else
                span2 = span2[1..];
        }

        return minDistance;
    }
}