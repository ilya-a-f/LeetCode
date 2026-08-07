public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var result = new List<IList<int>>();
        var path = new Stack<int>();
        Factorize(n, factor: 2);
        return result;

        void Factorize(int remaining, int factor)
        {
            for (; factor * factor <= remaining; factor++)
            {
                var (quotient, remainder) = int.DivRem(remaining, factor);

                if (remainder == 0)
                {
                    path.Push(factor);
                    result.Add([..path, quotient]);
                    Factorize(quotient, factor);
                    path.Pop();
                }
            }
        }
    }
};