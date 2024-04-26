public class Solution
{
    public int MinMaxDifference(int num)
    {
        var str = num.ToString();
        var ch1 = str.First();
        var ch2 = str.FirstOrDefault(c => c != '9', '9');
        var min = int.Parse(str.Replace(ch1, '0'));
        var max = int.Parse(str.Replace(ch2, '9'));
        return max - min;
    }
}