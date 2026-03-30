public class Solution
{
    public bool CheckStrings(string s1, string s2)
    {
        var differences = 0;
        Span<int> odd = stackalloc int['z' - 'a' + 1];
        Span<int> evn = stackalloc int['z' - 'a' + 1];

        for (var i = 0; i < s1.Length; i++)
        {
            var span = int.IsOddInteger(i) ? odd : evn;
            var chr1 = s1[i] - 'a';
            var chr2 = s2[i] - 'a';

            if (span[chr1]++ == 0)
                differences += 1;

            if (--span[chr2] == 0)
                differences -= 1;
        }

        return differences == 0;
    }
}