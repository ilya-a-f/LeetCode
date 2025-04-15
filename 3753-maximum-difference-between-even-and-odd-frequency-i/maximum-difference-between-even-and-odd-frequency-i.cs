public class Solution
{
    public int MaxDifference(string s)
    {
        var frq = s.GroupBy(c => c, (c, g) => g.Count()).ToList();
        var max = frq.Where(int.IsOddInteger).Max();
        var min = frq.Where(int.IsEvenInteger).Min();
        return max - min;
    }
}