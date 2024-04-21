public class Solution
{
    public int SplitNum(int num)
    {
        var num1 = 0;
        var num2 = 0;
        var arr = num.ToString().Order().ToArray();

        for (var i = 0; i < arr.Length; i++)
        {
            var digit = arr[i] - '0';

            if (int.IsEvenInteger(i))
                num1 = num1 * 10 + digit;
            else
                num2 = num2 * 10 + digit;
        }

        return num1 + num2;
    }
}