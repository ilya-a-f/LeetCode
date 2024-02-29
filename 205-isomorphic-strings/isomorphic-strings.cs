public class Solution
{
    Dictionary<char, char> map1 = new();
    Dictionary<char, char> map2 = new();

    public bool IsIsomorphic(string s, string t) =>
        s.Select(a => s.IndexOf(a)).SequenceEqual(t.Select(b => t.IndexOf(b)));

}