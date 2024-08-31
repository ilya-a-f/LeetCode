public class Solution
{
    public int GenerateKey(int num1, int num2, int num3)
    {
        var result = 0;
        var nums = new[] { num1, num2, num3 };

        for (var i = 0; i < 4; i++)
        {
            var digit = int.MaxValue;

            foreach (var num in nums)
                digit = Math.Min(digit, GetDigit(num, i));

            result += digit * (int)Math.Pow(10, i);
        }

        return result;

        int GetDigit(int num, int i) => num / (int)Math.Pow(10, i) % 10;
    }
}