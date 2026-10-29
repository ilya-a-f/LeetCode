using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        k = Math.Min(k, 'z' - 'a' + 1);
        var result = new List<char>();
        var chars = 0;

        for (var i = 0; i < s.Length; i++)
        {
            if ((chars & 1 << s[i]) == 0)
            {
                chars |= 1 << s[i];
                result.Add(s[i]);
            }

            if (int.PopCount(chars) == k + 1)
            {
                var p = result[^(k + 1)];
                chars ^= 1 << p;
            }
        }

        return new string(AsSpan(result));
    }
}