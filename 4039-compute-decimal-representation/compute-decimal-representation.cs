public class Solution
{
    public int[] DecimalRepresentation(int n)
    {
        var result = new Stack<int>();
        var zeroes = 1;

        while (n > 0)
        {
            (n, var rem) = int.DivRem(n, 10);

            if (rem != 0)
                result.Push(rem * zeroes);

            zeroes *= 10;
        }
        
        return result.ToArray();
    }
}