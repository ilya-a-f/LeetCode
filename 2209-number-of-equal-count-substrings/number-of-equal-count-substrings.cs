public class Solution
{
    const int maxChars = 'z' - 'a' + 1;

    public int EqualCountSubstrings(string s, int count)
    {
        var result = 0;

        for (var chars = 1; chars <= maxChars; chars++)
            AddResult(chars);

        return result;

        void AddResult(int chars)
        {
            var length = chars * count;
            var freq = new int['z' + 1];

            for (var i = 0; i < s.Length; i++)
            {
                if (++freq[s[i]] == count)
                    chars -= 1;

                if (i >= length && freq[s[i - length]]-- == count)
                    chars += 1;
                
                if (i >= length - 1 && chars == 0)
                    result += 1;
            }
        }
    }
}