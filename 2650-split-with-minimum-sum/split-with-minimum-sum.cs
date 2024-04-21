public class Solution
{
    public int SplitNum(int num)
    {
        var num1 = string.Empty;
        var num2 = string.Empty;
        var arr = num.ToString().ToCharArray();
        Array.Sort(arr);

        for (var i = 0; i < arr.Length; i++)
            if (int.IsEvenInteger(i))
                num1 += arr[i];
            else
                num2 += arr[i];

        return int.Parse(num1) + int.Parse(num2);
    }
}