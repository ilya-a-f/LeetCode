public class Solution
{
    public string ReverseByType(string s)
    {
        var buf = s.ToCharArray();
        Reverse(buf, static c => char.IsLetter(c));
        Reverse(buf, static c => !char.IsLetter(c));
        return new string(buf);
    }

    public void Reverse(char[] buf, Predicate<char> shouldReverse)
    {
        var left = 0;
        var right = buf.Length - 1;

        while (left < right)
        {
            if (shouldReverse(buf[left]) && shouldReverse(buf[right]))
                (buf[left], buf[right]) = (buf[right--], buf[left++]);
            else if (!shouldReverse(buf[left]))
                left += 1;
            else if (!shouldReverse(buf[right]))
                right -= 1;
        }
    }
}