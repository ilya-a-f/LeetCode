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
                num *= 10;
                continue;
            }
            
            while (num % 10 == 9 || num >= n)
                num /= 10;

            num += 1;
        }

        return result;
    }
}