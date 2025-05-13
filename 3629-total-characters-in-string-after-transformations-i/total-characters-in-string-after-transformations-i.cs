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
            var z = freq['z'];

            for (var c = 'z'; c > 'a'; c--)
                freq[c] = freq[c - 1];

            freq['a'] = z;
            freq['b'] += z;
            freq['a'] %= Modulo;
            freq['b'] %= Modulo;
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