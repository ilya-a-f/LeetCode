public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var result = 0;

        var fst = new int['z' - 'a' + 1];
        var lst = new int['z' - 'a' + 1];
        Array.Fill(fst, -1);
        Array.Fill(lst, -1);

        for (var i = 0; i < s.Length; i++)
        {
            if (fst[s[i] - 'a'] == -1)
                fst[s[i] - 'a'] = i;
            
            lst[s[i] - 'a'] = i;
        }

        for (var c = 0; c < 'z' - 'a' + 1; c++)
        {
            var mid = 0;

            for (var j = fst[c] + 1; j < lst[c]; j++)
            {
                if ((mid & 1 << s[j]) == 0)
                {
                    mid |= 1 << s[j];
                    result += 1;
                }
            }
        }

        return result;
    }
}