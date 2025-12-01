public class Solution
{
    public int MaxDistinct(string s) => s.ToHashSet().Count;
}