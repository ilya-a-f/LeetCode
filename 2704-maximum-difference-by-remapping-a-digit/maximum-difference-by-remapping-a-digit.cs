public class Solution
{
    public int MinMaxDifference(int num)
    {
        var str = num.ToString();
        var max = int.MinValue;
        var min = int.MaxValue;

        foreach (var chr in str)
        {
            max = Math.Max(max, int.Parse(str.Replace(chr, '9')));
            min = Math.Min(min, int.Parse(str.Replace(chr, '0')));
        }

        // Console.WriteLine($"max={max} min={min}");

        return max - min;
    }
}