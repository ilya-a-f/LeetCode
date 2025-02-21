public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>(n);
        var size = (int)Math.Log10(n) + 1;
        var buffer = new List<int>(size + 1);
        buffer.Add(1);

        while (result.Count < n)
        {
            var num = GetNum(buffer);

            if (num <= n)
            {
                result.Add(num);
                buffer.Add(0);
            }
            else
            {
                while (buffer[^1] == 9)
                    buffer.RemoveAt(buffer.Count - 1);
                
                buffer[^1] += 1;
            }
        }

        return result;

        int GetNum(IList<int> list)
        {
            var result = 0;
            foreach (var num in list)
                result = result * 10 + num;

            return result;
        }
    }
}