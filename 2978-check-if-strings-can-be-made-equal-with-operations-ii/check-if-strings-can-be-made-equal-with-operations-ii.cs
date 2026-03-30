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
            var f1 = span[s1[i] - 'a'] += 1;
            var f2 = span[s2[i] - 'a'] -= 1;

            if (f1 == 0)
                differences -= 1;

            if (f1 == 1)
                differences += 1;

            if (f2 == 0)
                differences -= 1;

            if (f2 == -1)
                differences += 1;
        }

        return differences == 0;
    }
}