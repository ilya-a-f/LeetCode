public class Solution
{
    int[] arabic = [1, 4, 5, 9, 10, 40, 50, 90, 100, 400, 500, 900, 1000];
    string[] roman = ["I", "IV", "V", "IX", "X", "XL", "L", "XC", "C", "CD", "D","CM", "M"];

    public string IntToRoman(int num)
    {
        var result = new StringBuilder();

        for (var i = arabic.Length - 1; i >= 0 && num != 0; i--)
        {
            while (num >= arabic[i] && num != 0)
            {
                result.Append(roman[i]);
                num -= arabic[i];
            }
        }

        return result.ToString();
    }
}