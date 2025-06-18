public class Solution
{
    public IList<IList<int>> FindRLEArray(int[][] encoded1, int[][] encoded2)
    {        
        var (i1, freq1) = (-1, 0);
        var (i2, freq2) = (-1, 0);
        var result = new List<IList<int>>();

        while (i1 < encoded1.Length && i2 < encoded2.Length)
        {
            if (freq1 == 0 && ++i1 < encoded1.Length)
            {
                freq1 = encoded1[i1][1];
            }
            else if (freq2 == 0 && ++i2 < encoded2.Length)
            {
                freq2 = encoded2[i2][1];
            }
            else if (freq1 > 0 && freq2 > 0)
            {
                var val = encoded1[i1][0] * encoded2[i2][0];
                var min = Math.Min(freq1, freq2);
                freq1 -= min;
                freq2 -= min;

                if (result.Count == 0 || result[^1][0] != val)
                    result.Add(new[] { val, min });
                else
                    result[^1][1] += min;
            }
        }

        return result;
    }
}