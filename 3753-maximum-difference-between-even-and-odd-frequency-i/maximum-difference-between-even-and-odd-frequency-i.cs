public class Solution
{
    public int MaxDifference(string s)
    {
        var groups = s.GroupBy(c => c);
        var frq = groups.Select(g => g.Count()).ToList();
        var max = frq.Where(int.IsOddInteger).Max();
        var min = frq.Where(int.IsEvenInteger).Min();
        return max - min;
    }
}