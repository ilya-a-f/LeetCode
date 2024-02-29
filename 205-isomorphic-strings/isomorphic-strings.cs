public class Solution
{
    Dictionary<char, char> map1 = new();
    Dictionary<char, char> map2 = new();

    public bool IsIsomorphic(string s, string t) =>
        s.Zip(t).Distinct().Count() == s.Distinct().Count() &&
        s.Distinct().Count() == t.Distinct().Count();

}