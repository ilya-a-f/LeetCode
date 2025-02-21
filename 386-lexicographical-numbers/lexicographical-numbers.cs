public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>(n);
        var buffer = new StringBuilder();
        buffer.Append('1');

        while (result.Count < n)
        {
            var num = int.Parse(buffer.ToString());
            if (num <= n)
            {
                result.Add(num);
                buffer.Append('0');
            }
            else
            {
                while (buffer[^1] == '9')
                    buffer.Length -= 1;
                
                buffer[^1] = (char)(buffer[^1] + 1);
            }
        }

        return result;
    }
}