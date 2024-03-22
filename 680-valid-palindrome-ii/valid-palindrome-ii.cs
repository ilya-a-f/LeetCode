public class Solution
{
    public bool ValidPalindrome(string s)
    {
        while (s.Length > 1)
            if (s[0] == s[^1])
                s = s[1..^1];
            else return
                s[1 ..].SequenceEqual(s[1 ..].Reverse()) ||
                s[..^1].SequenceEqual(s[..^1].Reverse());

        return true;
    }
}