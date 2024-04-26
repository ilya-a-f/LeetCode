public class Solution
{
    public int MinMaxDifference(int num)
    {
        var str = num.ToString();
        var chr = str.FirstOrDefault(c => c != '9', '9');
        var min = int.Parse(str.Replace(str[0], '0'));
        var max = int.Parse(str.Replace(chr, '9'));
        return max - min;
    }
}