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
        var indices1 = dict[word1];
        var indices2 = dict[word2];
        var n1 = indices1.Count;
        var n2 = indices2.Count;

        for (int i1 = 0, i2 = 0; i1 < n1 && i2 < n2;)
        {
            var distance = Math.Abs(indices1[i1] - indices2[i2]);
            minDistance = Math.Min(distance, minDistance);

            if (indices1[i1] < indices2[i2])
                i1++;
            else
                i2++;
        }

        return minDistance;
    }
}