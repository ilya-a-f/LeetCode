public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var num = 1;
        var result = new List<int>(n);

        while (result.Count < n)
        {
            result.Add(num);

            if (num * 10 <= n)
            {
                num *= 10;
            }
            else
            {
                while (num % 10 == 9 || num >= n)
                    num /= 10;

                num += 1;
            }
        }

        return result;
    }
}