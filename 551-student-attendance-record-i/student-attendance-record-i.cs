public class Solution
{
    public bool CheckRecord(string s) => s.Count(c => c == 'A') < 2 && !s.Contains("LLL");
}