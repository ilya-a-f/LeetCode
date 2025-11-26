public class Solution
{
    public bool DoesAliceWin(string s)
    {
        var count = s.Count("aeiou".Contains);
        return count > 0;
    }
}