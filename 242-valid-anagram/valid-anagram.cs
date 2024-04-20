public class Solution
{
    public bool IsAnagram(string s, string t) =>
        s.Order().SequenceEqual(t.Order());
}