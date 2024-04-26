public class Solution
{
    public int MinMaxDifference(int num)
    {
        var max = int.MinValue;
        var min = int.MaxValue;
        var str = num.ToString();

        for (var i = 0; i <= 9; i++)
        {
            var c = (char)(i + '0');
            max = Math.Max(max, int.Parse(str.Replace(c, '9')));
            min = Math.Min(min, int.Parse(str.Replace(c, '0')));
        }

        return max - min;
    }
}