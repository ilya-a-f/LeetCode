public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        var count = 0;
        var chars = s1
            .GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        for (var right = 0; right < s2.Length; right++)
        {
            var left = right - s1.Length;

            // expand window
            if (chars.ContainsKey(s2[right]) && chars[s2[right]]-- > 0)
                count += 1;

            // shrink window
            if (left >= 0 && chars.ContainsKey(s2[left]) && ++chars[s2[left]] > 0)
                count -= 1;

            // found permutation
            if (count == s1.Length)
                return true;
        }

        return false;
    }
}