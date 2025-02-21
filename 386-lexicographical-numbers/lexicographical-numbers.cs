public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>([1]);
        var num = 1;

        while (result.Count < n)
        {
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

            result.Add(num); 
        }

        return result;
    }
}