public class Solution
{
    public int CountOperations(int num1, int num2)
    {
        var result = 0;

        while (num1 != 0 & num2 != 0)
        {
            var max = Math.Max(num1, num2);
            var min = Math.Min(num1, num2);
            num1 = min;
            num2 = max - min;
            result += 1;
        }

        return result;
    }
}