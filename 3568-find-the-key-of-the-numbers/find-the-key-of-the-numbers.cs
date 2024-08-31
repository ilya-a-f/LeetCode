public class Solution
{
    public int GenerateKey(int num1, int num2, int num3)
    {
        var result = 0;
        var nums = new[] { num1, num2, num3 };

        for (var rank = 1; rank <= 1000; rank *= 10)
            result += rank * nums.Min(num => num / rank % 10);

        return result;
    }
}