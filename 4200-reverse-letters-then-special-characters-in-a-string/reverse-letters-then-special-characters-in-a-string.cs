public class Solution
{
    public string ReverseByType(string s)
    {
        var buf = s.ToCharArray();
        Reverse(buf, c => char.IsLetter(c));
        Reverse(buf, c => !char.IsLetter(c));
        return new(buf);
    }

    public void Reverse(char[] buf, Predicate<char> predicate)
    {
        var left = 0;
        var right = buf.Length - 1;

        while (left < right)
        {
            while (left < right && predicate(buf[left]))
                left += 1;

            while (left < right && predicate(buf[right]))
                right -= 1;

            (buf[left], buf[right]) = (buf[right], buf[left]);
            left += 1;
            right -= 1;
        }
    }
}