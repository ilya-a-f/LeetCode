public class Solution : VersionControl
{
    public int FirstBadVersion(int n)
    {
        var min = 1;
        var max = n;

        while (min <= max)
        {
            var cur = min + (max - min) / 2;

            if (IsBadVersion(cur))
            {
                max = cur - 1;
            }
            else
            {
                min = cur + 1;
            }
        }

        return min;
    }
}