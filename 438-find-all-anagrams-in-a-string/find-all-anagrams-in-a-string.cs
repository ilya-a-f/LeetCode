public class Solution
{
    public IList<int> FindAnagrams(string s, string p)
    {
        var count = 0;
        var result = new List<int>();
        var chars = p.GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        for (var right = 0; right < s.Length; right++)
        {
            var left = right - p.Length;

            // expand window
            if (chars.ContainsKey(s[right]) && chars[s[right]]-- > 0)
                count += 1;

            // shrink window
            if (left >= 0 && chars.ContainsKey(s[left]) && ++chars[s[left]] > 0)
                count -= 1;

            // found permutation
            if (count == p.Length)
                result.Add(left + 1);
        }

        return result;
    }
}