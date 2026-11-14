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
        var gtOrEq = freq.All(f => int.IsPositive(diff1 += f));

        var ltOrEq = true;
        for (int i = 0, diff = 0; i < n; i++)
        {
            diff += freq[i];
            ltOrEq &= diff <= 0;
        }

        return gtOrEq || ltOrEq;
    }
}