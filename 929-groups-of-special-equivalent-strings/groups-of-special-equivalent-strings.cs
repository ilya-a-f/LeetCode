public class Solution
{
    public int NumSpecialEquivGroups(string[] words) =>
        words.GroupBy(Normalize).Count();

    public string Normalize(string word)
    {
        var n = word.Length;
        var half = (n + 1) / 2;
        Span<char> buff = stackalloc char[n];

        for (var i = 0; i < n; i++)
        {
            if (int.IsEvenInteger(i))
                buff[i / 2] = word[i];
            else if (int.IsOddInteger(i))
                buff[i / 2 + half] = word[i];
        }

        buff[..half].Sort();
        buff[half..].Sort();
        return new string(buff);
    }
}