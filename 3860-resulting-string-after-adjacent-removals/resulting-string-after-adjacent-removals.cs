public class Solution
{
    public string ResultingString(string s)
    {
        const int Size = 'z' - 'a' + 1;
        var result = new StringBuilder();

        foreach (var c in s)
        {
            var prev = (c - 'a' - 1 + Size) % Size + 'a';
            var next = (c - 'a' + 1 + Size) % Size + 'a';

            if (result.Length > 0 && result[^1] == prev ||
                result.Length > 0 && result[^1] == next)
                result.Length -= 1;
            else
                result.Append(c);
        }

        return result.ToString();
    }
}