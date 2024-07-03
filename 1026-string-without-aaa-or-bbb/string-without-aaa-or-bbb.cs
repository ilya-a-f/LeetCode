public class Solution
{
    public string StrWithout3a3b(int a, int b)
    {
        var buffer = new StringBuilder();
        Recursive(a, b, 'a', 'b');
        return buffer.ToString();

        void Recursive(int a, int b, char letterA, char letterB)
        {
            if (a == 0 && b == 0)
                return;
        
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
        
            Recursive(a, b, letterA, letterB);
        }
    }
}