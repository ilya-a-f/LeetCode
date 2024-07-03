public class Solution
{
    public string StrWithout3a3b(int a, int b)
    {
        var buffer = new StringBuilder();

        while (a != 0 || b != 0)
        {
            switch (buffer)
            {
                case [.., 'b', 'b']:
                case not [.., 'a', 'a'] when a > b:
                    buffer.Append('a');
                    a -= 1;
                    break;
                
                default:
                    buffer.Append('b');
                    b -= 1;
                    break;
            }
        }

        return buffer.ToString();
    }
}