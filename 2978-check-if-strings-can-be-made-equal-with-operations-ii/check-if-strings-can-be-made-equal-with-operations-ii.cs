public class Solution
{
    public bool CheckStrings(string s1, string s2)
    {
        Span<int> odd = stackalloc int['z' + 1];
        Span<int> evn = stackalloc int['z' + 1];

        for (var i = 0; i < s1.Length; i++)
        {
            var span = int.IsOddInteger(i) ? odd : evn;
            span[s1[i]] += 1;
            span[s2[i]] -= 1;
        }

        return odd.IndexOfAnyExcept(0) == -1
            && evn.IndexOfAnyExcept(0) == -1;
    }
}