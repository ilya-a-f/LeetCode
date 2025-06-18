public class Solution
{
    public IList<IList<int>> FindRLEArray(int[][] encoded1, int[][] encoded2)
    {        
        var (i1, val1, freq1) = (-1, 0, 0);
        var (i2, val2, freq2) = (-1, 0, 0);
        var result = new List<IList<int>>();

        while (i1 < encoded1.Length && i2 < encoded2.Length)
        {
            if (freq1 == 0)
            {
                if (++i1 < encoded1.Length)
                {
                    val1  = encoded1[i1][0];
                    freq1 = encoded1[i1][1];
                    continue;
                }
            }

            if (freq2 == 0)
            {
                if (++i2 < encoded2.Length)
                {
                    val2  = encoded2[i2][0];
                    freq2 = encoded2[i2][1];
                    continue;
                }
            }
                
            var freq = Math.Min(freq1, freq2);
            var val = val1 * val2;

            if (result.Count > 0 && result[^1][0] == val)
                result[^1][1] += freq;
            else
                result.Add(new[] { val, freq });

            freq1 -= freq;
            freq2 -= freq;
        }

        return result;
    }
}