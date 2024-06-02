public class Solution
{
    public int MinimumChairs(string s, int n = 0) =>
        s.Max(c => n += c == 'E' ? +1 : -1);
}