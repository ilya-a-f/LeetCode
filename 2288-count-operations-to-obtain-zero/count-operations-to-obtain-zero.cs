public class Solution
{
    public int CountOperations(int num1, int num2, int count = 0)
    {
        if (num1 == 0 || num2 == 0)
        {
            return count;
        }

        var max = Math.Max(num1, num2);
        var min = Math.Min(num1, num2);

        return CountOperations(min, max - min, count + 1);
    }
}