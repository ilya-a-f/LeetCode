public class Solution
{
    public int CountOperations(int num1, int num2) =>
        num1 == 0 || num2 == 0 ? 0 :
            CountOperations(Math.Min(num1, num2), Math.Abs(num1 - num2)) + 1;
}