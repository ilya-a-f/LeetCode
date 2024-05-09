public class Solution
{
    public int CaptureForts(int[] forts)
    {
        var result = 0;
        var length = 0;
        int? prevFort = null;

        foreach (var fort in forts)
        {
            if (fort + prevFort == 0)
                result = Math.Max(result, length);

            length = fort == 0 ? length + 1 : 0;
            prevFort = fort == 0 ? prevFort : fort;
        }

        return result;
    }
}