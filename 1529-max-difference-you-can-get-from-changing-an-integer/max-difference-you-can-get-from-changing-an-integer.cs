public class Solution
{
    public int MaxDiff(int num)
    {
        var max = num;
        var min = num;
        var str = num.ToString();

        for (var f = '0'; f <= '9'; f++)
        for (var t = '0'; t <= '9'; t++)
        {
            var cur = str.Replace(f, t);
            if (cur[0] == '0')
                continue;

            var parsed = int.Parse(cur);
            max = int.Max(max, parsed);
            min = int.Min(min, parsed);
        }

        return max - min;
    }
}