public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var result = new List<IList<int>>();
        var current = new Stack<int>();
        Factorize(n, factor: 2);
        return result;

        void Factorize(int value, int factor)
        {
            for (; factor * factor <= value; factor++)
            {
                var (quotient, remainder) = int.DivRem(value, factor);

                if (remainder == 0)
                {
                    current.Push(factor);
                    result.Add([..current, quotient]);
                    Factorize(quotient, factor);
                    current.Pop();
                }
            }
        }
    }
};