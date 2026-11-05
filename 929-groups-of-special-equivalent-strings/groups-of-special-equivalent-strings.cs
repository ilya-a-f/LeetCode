public class Solution
{
    public int NumSpecialEquivGroups(string[] words) =>
        words.GroupBy(Normalize).Count();

    public string Normalize(string word)
    {
        var n = word.Length;
        var half = word.Length / 2;
        Span<char> buff = stackalloc char[n];
        var index = 0;

        for (var i = 0; i < n; i += 2)
            buff[index++] = word[i];

        for (var i = 1; i < n; i += 2)
            buff[index++] = word[i];

        buff[..half].Sort();
        buff[half..].Sort();
        return new string(buff);
    }
}