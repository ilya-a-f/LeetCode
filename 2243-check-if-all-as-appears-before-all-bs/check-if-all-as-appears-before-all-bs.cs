public class Solution
{
    public bool CheckString(string s, bool bNotFound = true) =>
        s.All(c => (bNotFound &= c != 'b') || c != 'a');
}