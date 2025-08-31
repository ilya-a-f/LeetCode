public class Solution
{
    public int MinSteps(string s, string t)
    {
        Span<int> freq = stackalloc int['z' + 1];

        foreach (var c in s)
            freq[c] += 1;
        
        foreach (var c in t)
            freq[c] -= 1;
        
        var result = 0;
        foreach (var f in freq)
            result += Math.Abs(f);
        
        return result / 2;
    }
}