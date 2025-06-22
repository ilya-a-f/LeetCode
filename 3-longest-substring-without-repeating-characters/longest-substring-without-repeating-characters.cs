public class Solution
{
    public int LengthOfLongestSubstring(string s)
    {
        var left = 0;
        var right = 0;
        var result = 0;
        var currentChars = new HashSet<char>();

        while (right < s.Length)
        {
            while (currentChars.Contains(s[right]))
                currentChars.Remove(s[left++]);

            currentChars.Add(s[right++]);
            result = Math.Max(result, right - left);
        }

        return result;
    }
}