public class Solution
{
    public int[] DecimalRepresentation(int n)
    {
        var result = new Stack<int>();
        var power = 1;

        for (; n > 0; n /= 10)
        {
            var component = n % 10 * power;
            if (component != 0)
                result.Push(component);

            power *= 10;
        }

        return result.ToArray();
    }
}