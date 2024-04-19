public class Solution
{
    public string ReversePrefix(string word, char ch)
    {
        var a = word.ToCharArray();
        var i = word.IndexOf(ch);

        if (i >= 0)
            Array.Reverse(a, 0, i + 1);

        return new string(a);
    }
}