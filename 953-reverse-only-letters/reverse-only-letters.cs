public class Solution
{
    public string ReverseOnlyLetters(string s)
    {
        var chars = s.ToCharArray();
        var start = 0;
        var end = chars.Length - 1;

        while (start < end)
        {
            if (!char.IsLetter(chars[start]))
            {
                start += 1;
            }
            else if (!char.IsLetter(chars[end]))
            {
                end -= 1;
            }
            else
            {
                var tmp = chars[start];
                chars[start] = chars[end];
                chars[end] = tmp;
                start += 1;
                end -= 1;
            }
        }

        return new string(chars);
    }
}