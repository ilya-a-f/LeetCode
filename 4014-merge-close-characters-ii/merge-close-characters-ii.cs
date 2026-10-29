public class Solution
{
    public string MergeCharacters(string s, int k)
    {
        var chars = 0;
        var result = new StringBuilder();

        for (var i = 0; i < s.Length; i++)
        {
            if ((chars & 1 << s[i]) == 0)
            {
                chars |= 1 << s[i];
                result.Append(s[i]);
            }

            if (int.PopCount(chars) > k)
            {
                var p = result[^(k + 1)];
                chars ^= 1 << p;
            }
        }

        return result.ToString();
    }
}