public class Solution
{
    public int MinSwaps(string s)
    {
        var result = 0;
        var balance = 0; 
        var buf = s.ToCharArray().AsSpan();

        while (buf.Length > 0)
        {
            balance += buf[0] == '[' ? +1 : -1;

            if (balance < 0)
            {
                while (buf[^1] == '[')
                    buf = buf[..^1];
                
                var tmp = buf[^1];
                buf[^1] = buf[0];
                buf[0] = tmp;
                balance += 2;
                result += 1;
            }

            buf = buf[1..];
        }

        return result;        
    }
}