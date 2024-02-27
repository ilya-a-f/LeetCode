public class Solution
{
    public int CountOperations(int num1, int num2)
    {
        if (num1 == 0 || num2 == 0)
        {
            return 0;
        }

        var max = Math.Max(num1, num2);
        var min = Math.Min(num1, num2);

        return CountOperations(min, max - min) + 1;
    }
}