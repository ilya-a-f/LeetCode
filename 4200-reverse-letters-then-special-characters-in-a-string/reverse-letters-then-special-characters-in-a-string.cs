public class Solution
{
    public string ReverseByType(string s)
    {
        var buf = s.ToCharArray();
        Reverse(buf, static c => char.IsLetter(c));
        Reverse(buf, static c => !char.IsLetter(c));
        return new(buf);
    }

    public void Reverse(char[] buf, Predicate<char> select)
    {
        var left = 0;
        var right = buf.Length - 1;

        for (; left < right; left++, right--)
        {
            while (left < right && !select(buf[left]))
                left += 1;

            while (left < right && !select(buf[right]))
                right -= 1;

            if (left < right)
            {
                var tmp = buf[left];
                buf[left] = buf[right];
                buf[right] = tmp;
            }
        }
    }
}