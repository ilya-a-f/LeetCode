public class Solution
{
    public int NumSpecialEquivGroups(string[] words) =>
        words.GroupBy(Normalize, StringComparer.Ordinal).Count();

    public string Normalize(string word)
    {
        var n = word.Length;
        var half = (n + 1) / 2;
        Span<char> buff = stackalloc char[n];

        for (var i = 0; i < n; i++)
        {
            var j = (i & 1) * half;
            buff[j + i / 2] = word[i];
        }

        buff[..half].Sort();
        buff[half..].Sort();
        return new string(buff);
    }
}