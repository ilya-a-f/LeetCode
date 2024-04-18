public class Solution
{
    public string AddStrings(string num1, string num2)
    {
        var result = new List<char>();
        var i1 = num1.Length - 1;
        var i2 = num2.Length - 1;
        var digit = 0;

        while (i1 >= 0 || i2 >= 0 || digit != 0)
        {
            digit += i1 >= 0 ? num1[i1] - '0' : 0;
            digit += i2 >= 0 ? num2[i2] - '0' : 0;
            result.Add((char)(digit % 10 + '0'));
            digit /= 10;
            i1 -= 1;
            i2 -= 1;
        }

        result.Reverse();
        return string.Concat(result);
    }
}