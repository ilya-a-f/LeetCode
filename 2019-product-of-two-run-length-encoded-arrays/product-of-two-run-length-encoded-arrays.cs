public class Solution
{
    public IList<IList<int>> FindRLEArray(int[][] encoded1, int[][] encoded2)
    {
        var freq1 = encoded1[0][1];
        var freq2 = encoded2[0][1];
        var result = new List<IList<int>>();

        for (int i1 = 0, i2 = 0; i1 < encoded1.Length && i2 < encoded2.Length;)
        {
            var val = encoded1[i1][0] * encoded2[i2][0];
            var min = Math.Min(freq1, freq2);

            if ((freq1 -= min) == 0 && ++i1 < encoded1.Length)
                freq1 = encoded1[i1][1];

            if ((freq2 -= min) == 0 && ++i2 < encoded2.Length)
                freq2 = encoded2[i2][1];

            if (result.Count == 0 || result[^1][0] != val)
                result.Add(new[] { val, min });
            else
                result[^1][1] += min;
        }

        return result;
    }
}