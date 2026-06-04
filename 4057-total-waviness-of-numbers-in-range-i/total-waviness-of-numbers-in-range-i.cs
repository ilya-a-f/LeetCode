public class Solution
{
    public int TotalWaviness(int num1, int num2)
    {
        var result = 0;

        for (var num = num1; num <= num2; num++)
            result += GetWaviness(num);

        return result;

        int GetWaviness(int num)
        {
            if (num < 100)
                return 0;

            var waviness = 0;

            (num, var digit1) = int.DivRem(num, 10);
            (num, var digit2) = int.DivRem(num, 10);

            for (; num > 0; num /= 10)
            {
                var digit3 = num % 10;

                if (digit2 > digit1 && digit2 > digit3 ||
                    digit2 < digit1 && digit2 < digit3)
                    waviness += 1;

                (digit1, digit2) = (digit2, digit3);
            }

            return waviness;
        }
    }
}