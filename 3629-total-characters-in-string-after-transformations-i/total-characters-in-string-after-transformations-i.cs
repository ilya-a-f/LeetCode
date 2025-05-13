public class Solution
{
    const int Modulo = 1_000_000_007;

    public int LengthAfterTransformations(string s, int t)
    {
        var freq = new int['z' + 1];

        foreach (var c in s)
            freq[c] += 1;

        for (var i = 0; i < t; i++)
        {
            var next = new int['z' + 1];

            for (var c = 'a'; c < 'z'; c++)
                next[c + 1] = freq[c];

            next['a'] += freq['z'];
            next['b'] += freq['z'];
            next['a'] %= Modulo;
            next['b'] %= Modulo;

            freq = next;
        }

        var result = 0;

        foreach (var f in freq)
        {
            result += f;
            result %= Modulo;
        }

        return result;
    }
}