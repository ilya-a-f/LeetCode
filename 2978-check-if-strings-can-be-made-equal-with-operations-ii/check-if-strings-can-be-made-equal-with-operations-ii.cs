public class Solution
{
    public bool CheckStrings(string s1, string s2)
    {
        var dicts = new Dictionary<char, int>[2]
        {
            new(), new(),
        };

        for (var i = 0; i < s1.Length; i++)
        {
            var dict = dicts[i % 2];

            dict.TryAdd(s1[i], 0);
            if (++dict[s1[i]] == 0)
                dict.Remove(s1[i]);

            dict.TryAdd(s2[i], 0);
            if (--dict[s2[i]] == 0)
                dict.Remove(s2[i]);
        }

        return dicts[0].Count == 0 && dicts[1].Count == 0;
    }
}