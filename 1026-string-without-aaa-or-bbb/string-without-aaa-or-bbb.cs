public class Solution
{
    public string StrWithout3a3b(int a, int b)
    {
        var buf = new StringBuilder(a + b);

        while (a > 0 || b > 0)
        {
            if (a > b && buf is not [.., 'a', 'a'] || buf is [.., 'b', 'b'])
            {
                buf.Append('a');
                a -= 1;
            }
            else
            {
                buf.Append('b');
                b -= 1;
            }
        }

        return buf.ToString();
    }
}