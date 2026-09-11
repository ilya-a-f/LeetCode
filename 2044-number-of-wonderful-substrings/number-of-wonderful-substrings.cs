public class Solution
{
    public long WonderfulSubstrings(string word)
    {
        var parity = 0;
        var result = 0L;
        var dict = new Dictionary<int, int>() {{ 0, 1 }};

        foreach (var c in word)
        {
            parity ^= 1 << c;

            result += dict.GetValueOrDefault(parity);
            dict[parity] = dict.GetValueOrDefault(parity) + 1;

            for (var a = 'a'; a <= 'j'; a++)
                result += dict.GetValueOrDefault(parity ^ 1 << a);
        }

        return result;
    }
}