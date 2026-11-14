public class Solution
{
    public bool CheckIfCanBreak(string s1, string s2)
    {
        var n = 'z' - 'a' + 1;
        var freq = new int[n];

        foreach (var c in s1)
            freq[c - 'a']++;

        foreach (var c in s2)
            freq[c - 'a']--;

        var diff1 = 0;
        var diff2 = 0;

        var gtOrEq = freq.All(f => (diff1 += f) >= 0);
        var ltOrEq = freq.All(f => (diff2 += f) <= 0);
        return gtOrEq || ltOrEq;
    }
}