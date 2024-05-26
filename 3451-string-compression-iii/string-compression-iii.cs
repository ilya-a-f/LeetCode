public class Solution
{
    public string CompressedString(string word)
    {
        var result = new StringBuilder();
        var prev = word[0];
        var count = 1;

        foreach (var c in word.Skip(1))
        {
            if (c != prev || count == 9)
            {
                result.Append($"{count}{prev}");
                count = 0;
            }

            prev = c;
            count += 1;
        }

        if (count > 0)
        {
            result.Append($"{count}{prev}");
        }

        return result.ToString();
    }
}