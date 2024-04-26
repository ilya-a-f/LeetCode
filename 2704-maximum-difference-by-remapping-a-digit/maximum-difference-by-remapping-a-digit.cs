public class Solution
{
    public int MinMaxDifference(int num)
    {
        var max = int.MinValue;
        var min = int.MaxValue;
        var str = num.ToString();

        foreach (var chr in str)
        {
            max = Math.Max(max, int.Parse(str.Replace(chr, '9')));
            min = Math.Min(min, int.Parse(str.Replace(chr, '0')));
        }

        return max - min;
    }
}