public class Solution
{
    public int NumSpecialEquivGroups(string[] words) =>
        words.GroupBy(Normalize).Count();

    public string Normalize(string word)
    {
        var index = 0;
        var n = word.Length;
        Span<char> buff = stackalloc char[n];

        for (var i = 0; i < n; i += 2)
            buff[index++] = word[i];

        for (var i = 1; i < n; i += 2)
            buff[index++] = word[i];

        buff[..(n / 2)].Sort();
        buff[(n / 2)..].Sort();
        return new string(buff);
    }
}