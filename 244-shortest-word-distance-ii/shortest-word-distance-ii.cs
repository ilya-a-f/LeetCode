public class WordDistance
{
    Dictionary<string, List<int>> dict = new();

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
        int i1 = 0, i2 = 0;
        var indices1 = dict[word1];
        var indices2 = dict[word2];
        var minDistance = int.MaxValue;

        while (i1 < indices1.Count && i2 < indices2.Count)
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