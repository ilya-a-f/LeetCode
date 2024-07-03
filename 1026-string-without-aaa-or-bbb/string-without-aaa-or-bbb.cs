public class Solution
{
    public string StrWithout3a3b(int a, int b,
        char letterA = 'a', char letterB = 'b', StringBuilder buffer = null)
    {
        buffer ??= new StringBuilder();

        if (a == 0 && b == 0)
            return buffer.ToString();
        
        if (b > a)
            (a, b, letterA, letterB) = (b, a, letterB, letterA);

        if (buffer.Length < 2 || buffer[^1] != letterA || buffer[^2] != letterA)
        {
            buffer.Append(letterA);
            a -= 1;
        }
        else
        {
            buffer.Append(letterB);
            b -= 1;
        }
        
        return StrWithout3a3b(a, b, letterA, letterB, buffer);
    }
}