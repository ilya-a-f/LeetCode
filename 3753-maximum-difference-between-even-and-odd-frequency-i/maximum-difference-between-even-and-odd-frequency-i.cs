public class Solution
{
    public int MaxDifference(string s)
    {
        var freq = s.GroupBy(c => c, (_, g) => g.Count()).ToList();
        var max = freq.Where(int.IsOddInteger).Max();
        var min = freq.Where(int.IsEvenInteger).Min();
        return max - min;
    }
}