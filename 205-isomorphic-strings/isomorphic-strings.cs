public class Solution
{
    Dictionary<char, char> map1 = new();
    Dictionary<char, char> map2 = new();

    public bool IsIsomorphic(string s, string t) =>
        s.Zip(t).All(c =>
        {
            map1.TryAdd(c.First, c.Second);
            map2.TryAdd(c.Second, c.First);
            return map1[c.First] == c.Second && map2[c.Second] == c.First;
        });
}