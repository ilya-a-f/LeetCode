public class Solution
{
    public IList<IList<int>> FindRLEArray(int[][] encoded1, int[][] encoded2)
    {
        var result = new List<IList<int>>();
        var (i1, freq1) = (0, encoded1[0][1]);
        var (i2, freq2) = (0, encoded2[0][1]);

        while (i1 < encoded1.Length && i2 < encoded2.Length)
        {
            var freq = Math.Min(freq1, freq2);
            var val1 = encoded1[i1][0];
            var val2 = encoded2[i2][0];
            var val = val1 * val2;
            freq1 -= freq;
            freq2 -= freq;

            if (result.Count == 0 || result[^1][0] != val)
                result.Add(new[] { val, freq });
            else
                result[^1][1] += freq;

            if (freq1 == 0 && ++i1 < encoded1.Length)
                freq1 = encoded1[i1][1];

            if (freq2 == 0 && ++i2 < encoded2.Length)
                freq2 = encoded2[i2][1];
        }

        return result;
    }
}