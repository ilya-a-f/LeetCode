public class Solution
{
    public string AddStrings(string num1, string num2)
    {
        var length = Math.Max(num1.Length, num2.Length);
        var result = new List<char>(length);
        num1 = num1.PadLeft(length, '0');
        num2 = num2.PadLeft(length, '0');
        var i = length - 1;
        var digit = 0;

        while (i >= 0 || digit != 0)
        {
            digit += i >= 0 ? num1[i] - '0' : 0;
            digit += i >= 0 ? num2[i] - '0' : 0;
            result.Add((char)(digit % 10 + '0'));
            digit /= 10;
            i -= 1;
        }

        result.Reverse();
        return string.Concat(result);
    }
}