public class Solution
{
    const int MaxSize = 6;

    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>([1]);
        var num = 1;

        while (result.Count < n)
        {
            //Console.WriteLine($"num={num}");
            if (num >= n || num * 10 > n)
            {
                num += 1;
                while (num % 10 == 0)
                    num /= 10;
            }
            else
                num *= 10;

            //Console.WriteLine($"generated {num}");
            if (num <= n)
                result.Add(num); 
        }

        return result;

        void GenerateNext(int i)
        {

            
        }
    }
}