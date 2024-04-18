public class Solution
{
    public string AddStrings(string num1, string num2)
    {
        var length = Math.Max(num1.Length, num2.Length);
        var result = new List<char>(length + 1);
        var digit = 0;

        for (var i = 1; i <= length || digit != 0; i += 1)
        {
            digit += i <= num1.Length ? num1[^i] - '0' : 0;
            digit += i <= num2.Length ? num2[^i] - '0' : 0;
            result.Add((char)(digit % 10 + '0'));
            digit /= 10;
        }

        result.Reverse();
        return string.Concat(result);
    }
}