public class Solution : VersionControl
{
    public int FirstBadVersion(int n)
    {
        var minVer = 1;
        var maxVer = n;

        while (minVer < maxVer)
        {
            var curVer = minVer + (maxVer - minVer) / 2;

            if (!IsBadVersion(curVer))
                minVer = curVer + 1;
            else
                maxVer = curVer;
        }

        return minVer;
    }
}