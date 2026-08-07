public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var currentFactors = new Stack<int>();
        var result = new List<IList<int>>();
        Factorize(n, factor: 2);
        return result;

        void Factorize(int value, int factor)
        {
            for (; factor * factor <= value; factor++)
            {
                var (quotient, remainder) = int.DivRem(value, factor);

                if (remainder == 0)
                {
                    currentFactors.Push(factor);
                    Factorize(quotient, factor);
                    result.Add([..currentFactors, quotient]);
                    currentFactors.Pop();
                }
            }
        }
    }
};