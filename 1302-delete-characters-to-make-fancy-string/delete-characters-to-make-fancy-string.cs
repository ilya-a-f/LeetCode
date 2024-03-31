public class Solution
{
    public string MakeFancyString(string s, int count = 0, char prev = '\0') =>
        string.Concat(s.Where(c => (count = prev == (prev = c) ? count + 1 : 1) <= 2));
}