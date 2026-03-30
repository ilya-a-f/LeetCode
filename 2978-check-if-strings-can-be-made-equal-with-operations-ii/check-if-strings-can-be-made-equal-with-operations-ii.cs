public class Solution
{
    public bool CheckStrings(string s1, string s2)
    {
        Span<int> odd = stackalloc int['z' + 1];
        Span<int> evn = stackalloc int['z' + 1];

        for (var i = 0; i < s1.Length; i++)
        {
            if (int.IsOddInteger(i))
            {
                odd[s1[i]] += 1;
                odd[s2[i]] -= 1;
            }
            else
            {
                evn[s1[i]] += 1;
                evn[s2[i]] -= 1;
            }
        }

        return odd.IndexOfAnyExcept(0) == -1
            && evn.IndexOfAnyExcept(0) == -1;
    }
}