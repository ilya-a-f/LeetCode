public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>();
        var num = 1;

        while (result.Count < n)
        {
            result.Add(num); 

            if (num * 10 > n)
            {
                while (num % 10 == 9 || num >= n)
                    num /= 10;

                num += 1;
            }
            else
            {
                num *= 10;
            }
        }

        return result;
    }
}