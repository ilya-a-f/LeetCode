public class Solution
{
    public bool CheckString(string s, bool foundB = false) =>
        !s.Any(c => (foundB |= c == 'b') && c == 'a');
}