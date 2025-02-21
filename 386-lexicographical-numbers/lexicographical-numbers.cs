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
            }
            else
            {
                num += 1;
                while (num % 10 == 0)
                    num /= 10;
            }
        }

        return result;
    }
}