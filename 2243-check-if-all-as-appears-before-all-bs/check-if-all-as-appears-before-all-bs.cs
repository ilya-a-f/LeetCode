public class Solution
{
    public bool CheckString(string s, bool foundB = false) =>
        s.All(c => !(foundB |= c == 'b') || c != 'a');
}