using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MinSteps(string s, string t)
    {
        var hint = 'z' - 'a' + 1;
        var freq = new Dictionary<char, int>(hint);

        foreach (var c in s)
            GetValueRefOrAddDefault(freq, c, out _) += 1;

        foreach (var c in t)
            GetValueRefOrAddDefault(freq, c, out _) -= 1;

        return freq.Values.Sum(Math.Abs);
    }
}