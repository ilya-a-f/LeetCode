public class Solution
{
    public bool CheckString(IEnumerable<char> s, bool foundB = false) =>
        !s.Any(c => (foundB |= c == 'b') && c == 'a');
}