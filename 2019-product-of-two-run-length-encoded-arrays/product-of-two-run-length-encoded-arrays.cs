public class Solution
{
    public IList<IList<int>> FindRLEArray(int[][] encoded1, int[][] encoded2)
    {        
        var i1 = 0;
        var i2 = 0;
        var result = new List<IList<int>>();

        while (i1 < encoded1.Length && i2 < encoded2.Length)
        {
            if (encoded1[i1][1] == 0)
            {
                i1 += 1;
            }
            else if (encoded2[i2][1] == 0)
            {
                i2 += 1;
            }
            else
            {
                var min = Math.Min(encoded1[i1][1], encoded2[i2][1]);
                var val = encoded1[i1][0] * encoded2[i2][0];
                if (result.Count > 0 && result[^1][0] == val)
                    result[^1][1] += min;
                else
                    result.Add(new[] { val, min });

                encoded1[i1][1] -= min;
                encoded2[i2][1] -= min;
            }
        }

        return result;
    }
}