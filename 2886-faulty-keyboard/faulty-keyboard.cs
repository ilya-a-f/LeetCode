public class Solution
{
    public string FinalString(string s)
    {
        var chars = new List<char>();

        foreach (var c in s)
        {
            if (c == 'i')
                chars.Reverse();
            else
                chars.Add(c);
        }

        return string.Concat(chars);
    }
}