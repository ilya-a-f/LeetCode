public class Solution
{
    public bool CheckStrings(string s1, string s2)
    {
        var differences = 0;
        Span<int> odd = stackalloc int['z' + 1];
        Span<int> evn = stackalloc int['z' + 1];

        for (var i = 0; i < s1.Length; i++)
        {
            var span = int.IsOddInteger(i) ? odd : evn;

            if (span[s1[i]]++ == 0)
                differences += 1;

            if (--span[s2[i]] == 0)
                differences -= 1;
        }

        return differences == 0;
    }
}