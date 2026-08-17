public class Solution
{
    public int MaximumGap(string skill, string station)
    {
        var result = 0;
        var n = skill.Length;
        var m = station.Length;
        var indices1 = new int[n];
        var indices2 = new int[n];

        for (int i = 0, j = 0; i < n; i++, j++)
        {
            while (skill[i] != station[j])
                j++;

            indices1[i] = j;
        }

        for (int i = n - 1, j = m - 1; i >= 0; i--, j--)
        {
            while (skill[i] != station[j])
                j--;

            indices2[i] = j;
        }

        for (var i = 1; i < n; i++)
        {
            var right = indices2[i];
            var left = indices1[i - 1];
            result = Math.Max(result, right - left);
        }

        return result;
    }
}