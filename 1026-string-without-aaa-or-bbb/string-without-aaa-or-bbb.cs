public class Solution
{
    public string StrWithout3a3b(int a, int b)
    {
        var buffer = new StringBuilder();
        
        while (a != 0 || b != 0)
        {         
            Console.WriteLine($"a={a} b={b} buf={buffer}");
            if (a > b && buffer is not [.., 'a', 'a'] ||
                buffer is [.., 'b', 'b'])
            {
                buffer.Append('a');
                a -= 1;
            }
            else
            {
                buffer.Append('b');
                b -= 1;
            }
        }

        return buffer.ToString();
    }
}