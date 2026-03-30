public class Solution
{
    public bool CheckStrings(string s1, string s2)
    {
        var balance = 0;
        Span<int> odd = stackalloc int['z' - 'a' + 1];
        Span<int> evn = stackalloc int['z' - 'a' + 1];

        for (var i = 0; i < s1.Length; i++)
        {
            var span = (i & 1) == 1 ? odd : evn;

            if (span[s1[i] - 'a']++ == 0)
                balance += 1;

            if (--span[s2[i] - 'a'] == 0)
                balance -= 1;
        }

        return balance == 0;
    }
}