public class Solution
{
    public bool CheckString(string s, bool foundB = false) =>
        s.IndexOf("ba") == -1;
}