public class Solution
{
    public int[] DecimalRepresentation(int n)
    {
        var result = new Stack<int>();

        for (var power = 1; power <= n; power *= 10)
        {
            var component = n / power % 10;

            if (component != 0)
                result.Push(component * power);
        }

        return result.ToArray();
    }
}