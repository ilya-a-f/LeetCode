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
        var indices1 = AsSpan(dict[word1]);
        var indices2 = AsSpan(dict[word2]);

        while (!indices1.IsEmpty && !indices2.IsEmpty)
        {
            var distance = Math.Abs(indices1[0] - indices2[0]);
            minDistance = Math.Min(distance, minDistance);

            if (indices1[0] < indices2[0])
                indices1 = indices1[1..];
            else
                indices2 = indices2[1..];
        }

        return minDistance;
    }
}

/**
 * Your WordDistance object will be instantiated and called as such:
 * WordDistance obj = new WordDistance(wordsDict);
 * int param_1 = obj.Shortest(word1,word2);
 */