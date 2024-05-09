public class Solution
{
    public int CaptureForts(int[] forts)
    {
        var result = 0;
        var length = 0;
        var last = null as int?;

        foreach (var fort in forts)
        {
            if (fort == 0)
            {
                length += 1;
            }
            else
            {
                if (fort + last == 0)
                    result = Math.Max(result, length);
                length = 0;
                last = fort;
            }

            //Console.WriteLine($"res={result} len={length} last={last}");
        }

        return result;        
    }
}