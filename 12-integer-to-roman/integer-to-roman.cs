public class Solution
{
    int[] arabic = [1, 4, 5, 9, 10, 40, 50, 90, 100, 400, 500, 900, 1000];
    string[] roman = ["I", "IV", "V", "IX", "X", "XL", "L", "XC", "C", "CD", "D","CM", "M"];

    public string IntToRoman(int num)
    {
        var result = new StringBuilder();

        while (num > 0)
        {
            var i = Array.BinarySearch(arabic, num);
            if (i < 0)
                i = ~i - 1;

            result.Append(roman[i]);
            num -= arabic[i];
        }

        return result.ToString();
    }
}