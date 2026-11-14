public class Solution
{
    public bool CheckIfCanBreak(string s1, string s2)
    {
        var sum = 0;
        var gtOrEq = true;
        var ltOrEq = true;
        var n = 'z' - 'a' + 1;
        Span<int> freq = stackalloc int[n];

        foreach (var c in s1)
            freq[c - 'a']++;

        foreach (var c in s2)
            freq[c - 'a']--;

        foreach (var f in freq)
        {
            sum += f;
            gtOrEq &= sum >= 0;
            ltOrEq &= sum <= 0;
        }

        return gtOrEq || ltOrEq;
    }
}