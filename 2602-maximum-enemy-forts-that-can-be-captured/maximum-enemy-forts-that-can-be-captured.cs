public class Solution
{
    public int CaptureForts(int[] forts)
    {
        var result = 0;
        var length = 0;
        var last = null as int?;

        foreach (var fort in forts)
        {
            switch (fort)
            {
                case 0:
                    length += last.HasValue ? 1 : 0;
                    break;

                case 1:
                    if (last == -1)
                        result = Math.Max(result, length);

                    last = 1;
                    length = 0;
                    break;

                case -1:
                    if (last == 1)
                        result = Math.Max(result, length);

                    last = -1;
                    length = 0;
                    break;
            }
        }

        return result;        
    }
}