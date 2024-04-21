public class Solution
{
    public int SplitNum(int num)
    {
        var num1 = "0";
        var num2 = "0";
        var arr = num.ToString().Order().ToArray();

        for (var i = 0; i < arr.Length; i++)
            if (int.IsEvenInteger(i))
                num1 += arr[i];
            else
                num2 += arr[i];

        return int.Parse(num1) + int.Parse(num2);
    }
}