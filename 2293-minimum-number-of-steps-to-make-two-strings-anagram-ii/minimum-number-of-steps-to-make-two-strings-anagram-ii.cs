using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MinSteps(string s, string t)
    {
        var hint = 'z' - 'a' + 1;
        var freq = new Dictionary<char, int>(hint);

        foreach (var c in s)
            ++GetValueRefOrAddDefault(freq, c, out _);

        foreach (var c in t)
            --GetValueRefOrAddDefault(freq, c, out _);

        return freq.Values.Sum(Math.Abs);
    }
}