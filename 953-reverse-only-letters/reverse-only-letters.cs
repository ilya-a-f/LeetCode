public class Solution
{
    public string ReverseOnlyLetters(string s)
    {
        var chars = s.ToCharArray();
        var left = 0;
        var right = chars.Length - 1;

        while (left < right)
        {
            if (!char.IsLetter(chars[left]))
            {
                left += 1;
            }
            else if (!char.IsLetter(chars[right]))
            {
                right -= 1;
            }
            else
            {
                var tmp = chars[left];
                chars[left] = chars[right];
                chars[right] = tmp;
                left += 1;
                right -= 1;
            }
        }

        return new string(chars);
    }
}