public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var dict = new HashSet<char>();
        var list = new List<char>();

        for (int right = 0; right < s.Length; right++)
        {
            var c = s[right];

            if (dict.Add(c))
            {
                list.Add(c);
            }

            if (dict.Count > k)
            {
                var p = list[^(k + 1)];
                dict.Remove(p);
            }
        }

        return string.Concat(list);
    }
}