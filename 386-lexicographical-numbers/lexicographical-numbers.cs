public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var num = 1;
        var result = new List<int>(n);

        while (result.Count < n)
        {
            if (num <= n)
            {
                result.Add(num);
                
                if (num * 10 <= n)
                {
                    num *= 10;
                    continue;
                }
            }

            num += 1;
            for (; num % 10 == 0; num /= 10);
        }

        return result;
    }
}