public class Solution
{
    public int MaximumGap(string skill, string station)
    {
        var result = 0;
        var n = skill.Length;
        var m = station.Length;
        var left2right = Assign(0, n - 1, 0, m - 1);
        var right2left = Assign(n - 1, 0, m - 1, 0);

        for (var i = 1; i < n; i++)
        {
            var rightMost = right2left[i];
            var leftMost = left2right[i - 1];
            var gap = rightMost - leftMost;
            result = Math.Max(result, gap);
        }

        return result;

        int[] Assign(int iFrom, int iTo, int jFrom, int jTo)
        {
            var indices = new int[n];
            int i = iFrom, j = jFrom;
            int iDelta = Math.Sign(iTo - iFrom);
            int jDelta = Math.Sign(jTo - jFrom);

            while (i != iTo + iDelta && j != jTo + jDelta)
            {
                while (skill[i] != station[j])
                    j += jDelta;

                indices[i] = j;
                i += iDelta;
                j += jDelta;
            }

            return indices;
        }
    }
}