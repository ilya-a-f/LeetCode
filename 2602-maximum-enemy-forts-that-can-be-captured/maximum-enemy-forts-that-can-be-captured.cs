public class Solution
{
    public int CaptureForts(int[] forts)
    {
        var result = 0;
        var current = 0;
        int? prevFort = null;

        foreach (var fort in forts)
        {
            if (fort + prevFort == 0)
                result = Math.Max(result, current);

            current = fort == 0 ? current + 1 : 0;
            prevFort = fort == 0 ? prevFort : fort;
        }

        return result;
    }
}