public class Solution
{
    public string ClearDigits(string s)
    {
        var remove = 0;
        var result = new List<char>();

        for (var i = 1; i <= s.Length; i++)
        {
            if (char.IsDigit(s[^i]))
                remove += 1;
            else if (remove > 0)
                remove -= 1;
            else
                result.Add(s[^i]);
        }

        result.Reverse();
        return string.Concat(result);
    }
}