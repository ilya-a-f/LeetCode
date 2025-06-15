public class Solution
{
    public int MaxDiff(int num)
    {
        var max = int.MinValue;
        var min = int.MaxValue;
        var str = num.ToString();

        for (var f = '0'; f <= '9'; f++)
        for (var t = '0'; t <= '9'; t++)
        {
            if (f != str[0] || t != '0')
            {
                var replaced = str.Replace(f, t);
                var parsed = int.Parse(replaced);
                max = int.Max(max, parsed);
                min = int.Min(min, parsed);
            }
        }

        return max - min;
    }
}