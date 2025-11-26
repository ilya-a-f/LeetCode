public class Solution
{
    public bool DoesAliceWin(string s) => s.Any("aeiou".Contains);
}