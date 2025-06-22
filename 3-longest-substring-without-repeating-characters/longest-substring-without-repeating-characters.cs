public class Solution
{
    public int LengthOfLongestSubstring(string s)
    {
        var left = 0;
        var right = 0;
        var result = 0;
        var current = new HashSet<char>();

        while (right < s.Length)
        {
            while (current.Contains(s[right]))
                current.Remove(s[left++]);

            current.Add(s[right++]);
            result = Math.Max(result, right - left);
        }

        return result;
    }
}