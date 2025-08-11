public class Solution
{
    public int EqualCountSubstrings(string s, int count)
    {
        var alphabetSize = 'z' - 'a' + 1;
        return Enumerable.Range(1, alphabetSize).Sum(FixedLength);

        int FixedLength(int chars)
        {
            var result = 0;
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

            return result;
        }
    }
}